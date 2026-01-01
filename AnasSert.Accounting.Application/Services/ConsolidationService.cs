using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface IConsolidationService
    {
        Task<ConsolidationRunDto> CreateConsolidationRunAsync(CreateConsolidationRunDto request);
        Task<ConsolidationRunDto> ExecuteConsolidationAsync(int runId);
        Task<ConsolidationRunDto> GetConsolidationRunByIdAsync(int id);
        Task<IReadOnlyList<ConsolidationRunDto>> GetAllConsolidationRunsAsync();
        Task<ConsolidatedBalanceSheetDto> GetConsolidatedBalanceSheetAsync(int runId);
        Task<ConsolidatedIncomeStatementDto> GetConsolidatedIncomeStatementAsync(int runId);
        Task<CurrencyRateDto> CreateCurrencyRateAsync(CreateCurrencyRateDto request);
        Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency, DateTime date);
    }

    public class ConsolidationService : IConsolidationService
    {
        private readonly IAsyncRepository<ConsolidationRun> _runRepository;
        private readonly IAsyncRepository<ConsolidationCompany> _companyRepository;
        private readonly IAsyncRepository<ConsolidationEntry> _entryRepository;
        private readonly IAsyncRepository<IntercompanyElimination> _eliminationRepository;
        private readonly IAsyncRepository<CurrencyRate> _currencyRateRepository;
        private readonly IAsyncRepository<Company> _companyRepo;
        private readonly IAsyncRepository<ChartOfAccount> _accountRepo;
        private readonly IAsyncRepository<GeneralJournal> _journalRepo;
        private readonly IAsyncRepository<EntryDetail> _entryDetailRepo;
        private readonly IAsyncRepository<IntercompanyInvoice> _intercompanyInvoiceRepo;
        private readonly IAsyncRepository<IntercompanySettlement> _settlementRepo;
        private readonly IAsyncRepository<User> _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;

        public ConsolidationService(
            IAsyncRepository<ConsolidationRun> runRepository,
            IAsyncRepository<ConsolidationCompany> companyRepository,
            IAsyncRepository<ConsolidationEntry> entryRepository,
            IAsyncRepository<IntercompanyElimination> eliminationRepository,
            IAsyncRepository<CurrencyRate> currencyRateRepository,
            IAsyncRepository<Company> companyRepo,
            IAsyncRepository<ChartOfAccount> accountRepo,
            IAsyncRepository<GeneralJournal> journalRepo,
            IAsyncRepository<EntryDetail> entryDetailRepo,
            IAsyncRepository<IntercompanyInvoice> intercompanyInvoiceRepo,
            IAsyncRepository<IntercompanySettlement> settlementRepo,
            IAsyncRepository<User> userRepository,
            IUnitOfWork unitOfWork,
            IAuditService auditService)
        {
            _runRepository = runRepository;
            _companyRepository = companyRepository;
            _entryRepository = entryRepository;
            _eliminationRepository = eliminationRepository;
            _currencyRateRepository = currencyRateRepository;
            _companyRepo = companyRepo;
            _accountRepo = accountRepo;
            _journalRepo = journalRepo;
            _entryDetailRepo = entryDetailRepo;
            _intercompanyInvoiceRepo = intercompanyInvoiceRepo;
            _settlementRepo = settlementRepo;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _auditService = auditService;
        }

        public async Task<ConsolidationRunDto> CreateConsolidationRunAsync(CreateConsolidationRunDto request)
        {
            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var runNumber = $"CONS-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
                
                var run = new ConsolidationRun
                {
                    RunNumber = runNumber,
                    RunName = request.RunName,
                    ConsolidationType = request.ConsolidationType,
                    PeriodStartDate = request.PeriodStartDate,
                    PeriodEndDate = request.PeriodEndDate,
                    HoldingCompanyId = request.HoldingCompanyId,
                    Status = ConsolidationStatus.Draft,
                    Notes = request.Notes
                };

                _runRepository.Add(run);
                await _unitOfWork.SaveChangesAsync();

                // Add companies
                foreach (var companyId in request.CompanyIds)
                {
                    var company = await _companyRepo.GetByIdAsync(companyId);
                    if (company != null)
                    {
                        var exchangeRate = await GetExchangeRateAsync(company.CurrencyCode, "LYD", request.PeriodEndDate);
                        
                        var consolidationCompany = new ConsolidationCompany
                        {
                            ConsolidationRunId = run.Id,
                            CompanyId = companyId,
                            CurrencyCode = company.CurrencyCode,
                            ExchangeRate = exchangeRate,
                            ExchangeRateDate = request.PeriodEndDate,
                            IsIncluded = true
                        };

                        _companyRepository.Add(consolidationCompany);
                    }
                }

                await _unitOfWork.SaveChangesAsync();

                // Audit log
                await _auditService.LogAsync(new AuditLog
                {
                    EntityType = nameof(ConsolidationRun),
                    EntityId = run.Id,
                    Action = AuditAction.Create,
                    Description = $"Created consolidation run: {run.RunNumber}",
                    ActionDate = DateTime.UtcNow
                });

                return await MapToDtoAsync(run);
            });
        }

        public async Task<ConsolidationRunDto> ExecuteConsolidationAsync(int runId)
        {
            var run = await _runRepository.GetByIdAsync(runId);
            if (run == null)
                throw new Exception("Consolidation run not found");

            if (run.Status == ConsolidationStatus.Completed)
                throw new Exception("Consolidation run already completed");

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                run.Status = ConsolidationStatus.InProgress;
                run.RunDate = DateTime.UtcNow;
                _runRepository.Update(run);
                await _unitOfWork.SaveChangesAsync();

                // Get holding company
                var holdingCompany = await _companyRepo.GetByIdAsync(run.HoldingCompanyId);
                var consolidatedCurrency = holdingCompany?.CurrencyCode ?? "LYD";

                // Get all companies in the run
                var consolidationCompanies = (await _companyRepository.ListAllAsync())
                    .Where(c => c.ConsolidationRunId == runId && c.IsIncluded)
                    .ToList();

                // Step 1: Collect entries from all companies
                var allEntries = new List<ConsolidationEntry>();
                var accounts = await _accountRepo.ListAllAsync();
                var journals = await _journalRepo.ListAllAsync();
                var entryDetails = await _entryDetailRepo.ListAllAsync();

                foreach (var consolidationCompany in consolidationCompanies)
                {
                    var company = await _companyRepo.GetByIdAsync(consolidationCompany.CompanyId);
                    if (company == null) continue;

                    // Get all posted journals for the period
                    var companyJournals = journals
                        .Where(j => j.CompanyId == company.Id 
                            && j.Posted 
                            && j.JournalDate >= run.PeriodStartDate 
                            && j.JournalDate <= run.PeriodEndDate)
                        .ToList();

                    // Get entry details for these journals
                    var journalIds = companyJournals.Select(j => j.Id).ToList();
                    var companyEntryDetails = entryDetails
                        .Where(ed => journalIds.Contains(ed.JournalId))
                        .ToList();

                    // Group by account
                    var accountGroups = companyEntryDetails
                        .GroupBy(ed => ed.AccountId)
                        .ToList();

                    foreach (var accountGroup in accountGroups)
                    {
                        var account = accounts.FirstOrDefault(a => a.Id == accountGroup.Key);
                        if (account == null) continue;

                        var localAmount = accountGroup.Sum(ed => 
                            account.AccountNature == AccountNature.Debit 
                                ? ed.DebitAmount - ed.CreditAmount 
                                : ed.CreditAmount - ed.DebitAmount);

                        var consolidatedAmount = localAmount * consolidationCompany.ExchangeRate;

                        var entry = new ConsolidationEntry
                        {
                            ConsolidationRunId = run.Id,
                            CompanyId = company.Id,
                            AccountId = account.Id,
                            LocalAmount = localAmount,
                            ConsolidatedAmount = consolidatedAmount,
                            LocalCurrency = company.CurrencyCode,
                            ConsolidatedCurrency = consolidatedCurrency,
                            ExchangeRate = consolidationCompany.ExchangeRate,
                            EntryDate = run.PeriodEndDate,
                            Description = $"Consolidated entry for {account.AccountNameAR}"
                        };

                        _entryRepository.Add(entry);
                        allEntries.Add(entry);
                    }

                    consolidationCompany.ProcessedDate = DateTime.UtcNow;
                    _companyRepository.Update(consolidationCompany);
                }

                await _unitOfWork.SaveChangesAsync();

                // Step 2: Eliminate intercompany transactions
                await EliminateIntercompanyTransactionsAsync(run);

                // Step 3: Mark as completed
                run.Status = ConsolidationStatus.Completed;
                _runRepository.Update(run);
                await _unitOfWork.SaveChangesAsync();

                // Audit log
                await _auditService.LogAsync(new AuditLog
                {
                    EntityType = nameof(ConsolidationRun),
                    EntityId = run.Id,
                    Action = AuditAction.Post,
                    Description = $"Executed consolidation run: {run.RunNumber}",
                    ActionDate = DateTime.UtcNow
                });

                return await MapToDtoAsync(run);
            });
        }

        private async Task EliminateIntercompanyTransactionsAsync(ConsolidationRun run)
        {
            // Get all intercompany invoices
            var invoices = await _intercompanyInvoiceRepo.ListAllAsync();
            var settlements = await _settlementRepo.ListAllAsync();
            var accounts = await _accountRepo.ListAllAsync();

            var consolidationCompanies = (await _companyRepository.ListAllAsync())
                .Where(c => c.ConsolidationRunId == run.Id && c.IsIncluded)
                .Select(c => c.CompanyId)
                .ToList();

            // Eliminate intercompany invoices
            var intercompanyInvoices = invoices
                .Where(inv => inv.InvoiceDate >= run.PeriodStartDate 
                    && inv.InvoiceDate <= run.PeriodEndDate
                    && consolidationCompanies.Contains(inv.FromCompanyId)
                    && consolidationCompanies.Contains(inv.ToCompanyId)
                    && inv.InvoiceStatus == IntercompanyInvoiceStatus.Approved)
                .ToList();

            foreach (var invoice in intercompanyInvoices)
            {
                // Find accounts receivable/payable accounts
                var arAccount = accounts.FirstOrDefault(a => 
                    a.CompanyId == invoice.FromCompanyId 
                    && a.Type == AccountType.Asset);
                var apAccount = accounts.FirstOrDefault(a => 
                    a.CompanyId == invoice.ToCompanyId 
                    && a.Type == AccountType.Liability);

                if (arAccount != null && apAccount != null)
                {
                    var elimination = new IntercompanyElimination
                    {
                        ConsolidationRunId = run.Id,
                        FromCompanyId = invoice.FromCompanyId,
                        ToCompanyId = invoice.ToCompanyId,
                        AccountId = arAccount.Id,
                        EliminationAmount = invoice.TotalAmount,
                        Currency = invoice.FromCompany?.CurrencyCode ?? "LYD",
                        Description = $"Eliminate intercompany invoice: {invoice.InvoiceNumber}",
                        EliminationDate = invoice.InvoiceDate,
                        SourceInvoiceId = invoice.Id
                    };

                    _eliminationRepository.Add(elimination);
                }
            }

            // Eliminate intercompany settlements
            var intercompanySettlements = settlements
                .Where(s => s.SettlementDate >= run.PeriodStartDate 
                    && s.SettlementDate <= run.PeriodEndDate
                    && consolidationCompanies.Contains(s.FromCompanyId)
                    && consolidationCompanies.Contains(s.ToCompanyId)
                    && s.SettlementStatus == SettlementStatus.Completed)
                .ToList();

            foreach (var settlement in intercompanySettlements)
            {
                var elimination = new IntercompanyElimination
                {
                    ConsolidationRunId = run.Id,
                    FromCompanyId = settlement.FromCompanyId,
                    ToCompanyId = settlement.ToCompanyId,
                    EliminationAmount = settlement.SettlementAmount,
                    Currency = settlement.FromCompany?.CurrencyCode ?? "LYD",
                    Description = $"Eliminate intercompany settlement: {settlement.SettlementNumber}",
                    EliminationDate = settlement.SettlementDate,
                    SourceSettlementId = settlement.Id
                };

                _eliminationRepository.Add(elimination);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ConsolidationRunDto> GetConsolidationRunByIdAsync(int id)
        {
            var run = await _runRepository.GetByIdAsync(id);
            return run == null ? null! : await MapToDtoAsync(run);
        }

        public async Task<IReadOnlyList<ConsolidationRunDto>> GetAllConsolidationRunsAsync()
        {
            var runs = await _runRepository.ListAllAsync();
            var result = new List<ConsolidationRunDto>();

            foreach (var run in runs)
            {
                result.Add(await MapToDtoAsync(run));
            }

            return result;
        }

        public async Task<ConsolidatedBalanceSheetDto> GetConsolidatedBalanceSheetAsync(int runId)
        {
            var run = await _runRepository.GetByIdAsync(runId);
            if (run == null)
                throw new Exception("Consolidation run not found");

            var entries = await _entryRepository.ListAllAsync();
            var accounts = await _accountRepo.ListAllAsync();
            var companies = await _companyRepo.ListAllAsync();

            var runEntries = entries
                .Where(e => e.ConsolidationRunId == runId)
                .ToList();

            var accountBalances = runEntries
                .GroupBy(e => e.AccountId)
                .Select(g => new ConsolidatedAccountBalanceDto
                {
                    AccountId = g.Key,
                    AccountCode = accounts.FirstOrDefault(a => a.Id == g.Key)?.AccountCode ?? string.Empty,
                    AccountName = accounts.FirstOrDefault(a => a.Id == g.Key)?.AccountNameAR ?? string.Empty,
                    ConsolidatedAmount = g.Sum(e => e.ConsolidatedAmount),
                    CompanyBreakdown = g.Select(e => new CompanyAccountBalanceDto
                    {
                        CompanyId = e.CompanyId,
                        CompanyName = companies.FirstOrDefault(c => c.Id == e.CompanyId)?.CompanyName ?? string.Empty,
                        LocalAmount = e.LocalAmount,
                        LocalCurrency = e.LocalCurrency,
                        ConsolidatedAmount = e.ConsolidatedAmount,
                        ExchangeRate = e.ExchangeRate
                    }).ToList()
                })
                .ToList();

            var holdingCompany = await _companyRepo.GetByIdAsync(run.HoldingCompanyId);
            var currency = holdingCompany?.CurrencyCode ?? "LYD";

            return new ConsolidatedBalanceSheetDto
            {
                ConsolidationRunId = runId,
                AsOfDate = run.PeriodEndDate,
                Currency = currency,
                Accounts = accountBalances,
                TotalAssets = accountBalances
                    .Where(a => accounts.FirstOrDefault(ac => ac.Id == a.AccountId)?.Type == AccountType.Asset)
                    .Sum(a => a.ConsolidatedAmount),
                TotalLiabilities = accountBalances
                    .Where(a => accounts.FirstOrDefault(ac => ac.Id == a.AccountId)?.Type == AccountType.Liability)
                    .Sum(a => a.ConsolidatedAmount),
                TotalEquity = accountBalances
                    .Where(a => accounts.FirstOrDefault(ac => ac.Id == a.AccountId)?.Type == AccountType.Equity)
                    .Sum(a => a.ConsolidatedAmount)
            };
        }

        public async Task<ConsolidatedIncomeStatementDto> GetConsolidatedIncomeStatementAsync(int runId)
        {
            var run = await _runRepository.GetByIdAsync(runId);
            if (run == null)
                throw new Exception("Consolidation run not found");

            var balanceSheet = await GetConsolidatedBalanceSheetAsync(runId);
            var accounts = await _accountRepo.ListAllAsync();

            var revenueAccounts = balanceSheet.Accounts
                .Where(a => accounts.FirstOrDefault(ac => ac.Id == a.AccountId)?.Type == AccountType.Revenue)
                .ToList();

            var expenseAccounts = balanceSheet.Accounts
                .Where(a => accounts.FirstOrDefault(ac => ac.Id == a.AccountId)?.Type == AccountType.Expense)
                .ToList();

            var holdingCompany = await _companyRepo.GetByIdAsync(run.HoldingCompanyId);
            var currency = holdingCompany?.CurrencyCode ?? "LYD";

            return new ConsolidatedIncomeStatementDto
            {
                ConsolidationRunId = runId,
                PeriodStart = run.PeriodStartDate,
                PeriodEnd = run.PeriodEndDate,
                Currency = currency,
                RevenueAccounts = revenueAccounts,
                ExpenseAccounts = expenseAccounts,
                TotalRevenue = revenueAccounts.Sum(a => a.ConsolidatedAmount),
                TotalExpenses = expenseAccounts.Sum(a => a.ConsolidatedAmount),
                NetIncome = revenueAccounts.Sum(a => a.ConsolidatedAmount) - expenseAccounts.Sum(a => a.ConsolidatedAmount)
            };
        }

        public async Task<CurrencyRateDto> CreateCurrencyRateAsync(CreateCurrencyRateDto request)
        {
            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var rate = new CurrencyRate
                {
                    FromCurrency = request.FromCurrency,
                    ToCurrency = request.ToCurrency,
                    ExchangeRate = request.ExchangeRate,
                    RateDate = request.RateDate,
                    EffectiveDate = request.EffectiveDate ?? request.RateDate,
                    ExpiryDate = request.ExpiryDate,
                    Source = request.Source ?? "Manual",
                    IsActive = true
                };

                _currencyRateRepository.Add(rate);
                await _unitOfWork.SaveChangesAsync();

                return new CurrencyRateDto
                {
                    Id = rate.Id,
                    FromCurrency = rate.FromCurrency,
                    ToCurrency = rate.ToCurrency,
                    ExchangeRate = rate.ExchangeRate,
                    RateDate = rate.RateDate,
                    EffectiveDate = rate.EffectiveDate,
                    ExpiryDate = rate.ExpiryDate,
                    Source = rate.Source,
                    IsActive = rate.IsActive
                };
            });
        }

        public async Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency, DateTime date)
        {
            if (fromCurrency == toCurrency)
                return 1;

            var rates = await _currencyRateRepository.ListAllAsync();
            var rate = rates
                .Where(r => r.FromCurrency == fromCurrency 
                    && r.ToCurrency == toCurrency
                    && r.IsActive
                    && r.EffectiveDate <= date
                    && (r.ExpiryDate == null || r.ExpiryDate >= date))
                .OrderByDescending(r => r.RateDate)
                .FirstOrDefault();

            return rate?.ExchangeRate ?? 1; // Default to 1 if not found
        }

        private async Task<ConsolidationRunDto> MapToDtoAsync(ConsolidationRun run)
        {
            var companies = await _companyRepository.ListAllAsync();
            var eliminations = await _eliminationRepository.ListAllAsync();
            var allCompanies = await _companyRepo.ListAllAsync();
            var users = await _userRepository.ListAllAsync();

            var runCompanies = companies
                .Where(c => c.ConsolidationRunId == run.Id)
                .ToList();

            var runEliminations = eliminations
                .Where(e => e.ConsolidationRunId == run.Id)
                .ToList();

            return new ConsolidationRunDto
            {
                Id = run.Id,
                RunNumber = run.RunNumber,
                RunName = run.RunName,
                ConsolidationType = run.ConsolidationType,
                PeriodStartDate = run.PeriodStartDate,
                PeriodEndDate = run.PeriodEndDate,
                HoldingCompanyId = run.HoldingCompanyId,
                HoldingCompanyName = allCompanies.FirstOrDefault(c => c.Id == run.HoldingCompanyId)?.CompanyName,
                Status = run.Status,
                RunDate = run.RunDate,
                RunByUserId = run.RunByUserId,
                RunByUserName = users.FirstOrDefault(u => u.Id == run.RunByUserId)?.Username,
                Notes = run.Notes,
                Companies = runCompanies.Select(c => new ConsolidationCompanyDto
                {
                    Id = c.Id,
                    ConsolidationRunId = c.ConsolidationRunId,
                    CompanyId = c.CompanyId,
                    CompanyName = allCompanies.FirstOrDefault(comp => comp.Id == c.CompanyId)?.CompanyName,
                    CurrencyCode = c.CurrencyCode,
                    ExchangeRate = c.ExchangeRate,
                    ExchangeRateDate = c.ExchangeRateDate,
                    IsIncluded = c.IsIncluded,
                    ProcessedDate = c.ProcessedDate
                }).ToList(),
                Eliminations = (await Task.WhenAll(runEliminations.Select(async e =>
                {
                    var account = await _accountRepo.GetByIdAsync(e.AccountId);
                    return new IntercompanyEliminationDto
                    {
                        Id = e.Id,
                        ConsolidationRunId = e.ConsolidationRunId,
                        FromCompanyId = e.FromCompanyId,
                        FromCompanyName = allCompanies.FirstOrDefault(c => c.Id == e.FromCompanyId)?.CompanyName,
                        ToCompanyId = e.ToCompanyId,
                        ToCompanyName = allCompanies.FirstOrDefault(c => c.Id == e.ToCompanyId)?.CompanyName,
                        AccountId = e.AccountId,
                        AccountName = account?.AccountNameAR ?? string.Empty,
                        EliminationAmount = e.EliminationAmount,
                        Currency = e.Currency,
                        Description = e.Description,
                        EliminationDate = e.EliminationDate,
                        SourceInvoiceId = e.SourceInvoiceId,
                        SourceSettlementId = e.SourceSettlementId
                    };
                }))).ToList()
            };
        }
    }
}

