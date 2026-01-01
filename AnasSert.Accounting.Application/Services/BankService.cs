using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnasSert.Accounting.Application.Services
{
    public interface IBankService : IGenericService<BankAccount, BankAccountDto, CreateBankAccountDto, UpdateBankAccountDto>
    {

        Task DepositAsync(int id, BankTransactionDto transactionDto, string depositedBy);
        Task WithdrawAsync(int id, BankTransactionDto transactionDto, string withdrawnBy);
        Task TransferAsync(int fromAccountId, int toAccountId, BankTransactionDto transactionDto, string transferredBy);
        Task ReconcileStatementAsync(int accountId, BankStatementDto statementDto, string reconciledBy);
        Task CloseAsync(int id, string closedBy);
        Task FreezeAsync(int id, string frozenBy, string reason);
        Task UnfreezeAsync(int id, string unfrozenBy);
        Task SuspendAsync(int id, string suspendedBy, string reason);
        Task ReactivateAsync(int id, string reactivatedBy);
        Task<IReadOnlyList<BankStatementDto>> GetStatementHistoryAsync(int accountId);
        Task<IReadOnlyList<BankTransactionDto>> GetTransactionHistoryAsync(int accountId);
        Task<GeneralJournalDto> GenerateDepositJournalAsync(int transactionId, string createdBy);
        Task<GeneralJournalDto> GenerateWithdrawalJournalAsync(int transactionId, string createdBy);

        // Bank statement management methods
        Task<BankStatementDto> GetStatementByIdAsync(int statementId);
        Task<BankStatementDto> AddStatementAsync(CreateBankStatementDto statementDto, string createdBy);
        Task UpdateStatementAsync(int statementId, UpdateBankStatementDto statementDto, string modifiedBy);
        Task DeleteStatementAsync(int statementId);
    }

    public class BankService : IBankService, IGenericService<BankReconciliation, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto>
    {
        private readonly IAsyncRepository<BankAccount> _repository;
        private readonly IAsyncRepository<BankStatement> _statementRepository;
        private readonly IAsyncRepository<GeneralJournal> _journalRepository;
        private readonly IAsyncRepository<EntryDetail> _entryDetailRepository;
        private readonly IGeneralJournalService _journalService;
        private readonly IUnitOfWork _unitOfWork;
        
        // Added for generic service
        private readonly IAsyncRepository<BankReconciliation> _reconciliationRepository;

        public BankService(
            IAsyncRepository<BankAccount> repository,
            IAsyncRepository<BankStatement> statementRepository,
            IAsyncRepository<GeneralJournal> journalRepository,
            IAsyncRepository<EntryDetail> entryDetailRepository,
            IGeneralJournalService journalService,
            IUnitOfWork unitOfWork,
            IAsyncRepository<BankReconciliation> reconciliationRepository)
        {
            _repository = repository;
            _statementRepository = statementRepository;
            _journalRepository = journalRepository;
            _entryDetailRepository = entryDetailRepository;
            _journalService = journalService;
            _unitOfWork = unitOfWork;
            _reconciliationRepository = reconciliationRepository;
        }

        #region IBankService Implementation (BankAccount)
        public async Task<IReadOnlyList<BankAccountDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            var dtos = new List<BankAccountDto>();

            foreach (var entity in entities)
            {
                var dto = MapToDto(entity);
                dto.StatementHistory = await GetStatementHistoryAsync(entity.Id);
                dtos.Add(dto);
            }

            return dtos;
        }

        public async Task<BankAccountDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            var dto = MapToDto(entity);
            dto.StatementHistory = await GetStatementHistoryAsync(id);
            return dto;
        }

        private BankAccountDto MapToDto(BankAccount entity)
        {
            return new BankAccountDto
            {
                Id = entity.Id,
                AccountNumber = entity.AccountNumber,
                BankName = entity.BankName,
                BranchName = entity.BranchName,
                AccountType = entity.AccountType,
                CurrencyCode = entity.CurrencyCode,
                OpeningBalance = entity.OpeningBalance,
                CurrentBalance = entity.CurrentBalance,
                CompanyId = entity.CompanyId,
                Status = entity.Status,
                IsActive = entity.IsActive
            };
        }

        public async Task<BankAccountDto> CreateAsync(CreateBankAccountDto createDto, string createdBy)
        {
            var entity = new BankAccount
            {
                AccountNumber = createDto.AccountNumber,
                BankName = createDto.BankName,
                BranchName = createDto.BranchName,
                AccountType = createDto.AccountType,
                CurrencyCode = createDto.CurrencyCode,
                OpeningBalance = createDto.OpeningBalance,
                CurrentBalance = createDto.OpeningBalance,
                CompanyId = createDto.CompanyId,
                Status = BankAccountStatus.Active,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to create bank account");
        }

        public async Task UpdateAsync(int id, UpdateBankAccountDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == BankAccountStatus.Active)
            {
                entity.BankName = updateDto.BankName;
                entity.BranchName = updateDto.BranchName;
                entity.AccountType = updateDto.AccountType;
                entity.LastModifiedBy = modifiedBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == BankAccountStatus.Closed && entity.CurrentBalance == 0)
            {
                await _repository.DeleteAsync(entity);
            }
        }
        #endregion

        #region Bank Operations
        public async Task DepositAsync(int id, BankTransactionDto transactionDto, string depositedBy)
        {
            var account = await _repository.GetByIdAsync(id);
            if (account == null || account.Status != BankAccountStatus.Active) return;

            account.CurrentBalance += transactionDto.Amount;
            await _repository.UpdateAsync(account);
        }

        public async Task WithdrawAsync(int id, BankTransactionDto transactionDto, string withdrawnBy)
        {
            var account = await _repository.GetByIdAsync(id);
            if (account == null || account.Status != BankAccountStatus.Active ||
                account.CurrentBalance < transactionDto.Amount) return;

            account.CurrentBalance -= transactionDto.Amount;
            await _repository.UpdateAsync(account);
        }

        public async Task TransferAsync(int fromAccountId, int toAccountId, BankTransactionDto transactionDto, string transferredBy)
        {
            // Withdraw from source account
            await WithdrawAsync(fromAccountId, transactionDto, transferredBy);

            // Deposit to destination account
            await DepositAsync(toAccountId, transactionDto, transferredBy);
        }

        public async Task ReconcileStatementAsync(int accountId, BankStatementDto statementDto, string reconciledBy)
        {
            var account = await _repository.GetByIdAsync(accountId);
            if (account == null) return;

            var statement = new BankStatement
            {
                BankAccountId = accountId,
                StatementDate = statementDto.StatementDate,
                OpeningBalance = statementDto.OpeningBalance,
                ClosingBalance = statementDto.ClosingBalance,
                StatementFile = statementDto.StatementFile,
                IsReconciled = true,
                ReconciledBy = int.TryParse(reconciledBy, out int userId) ? userId : null,
                ReconciledDate = DateTime.UtcNow
            };

            await _statementRepository.AddAsync(statement);

            // Update account balance if needed
            if (account.CurrentBalance != statementDto.ClosingBalance)
            {
                // This might indicate a discrepancy that needs manual reconciliation
            }
        }

        public async Task CloseAsync(int id, string closedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == BankAccountStatus.Active && entity.CurrentBalance == 0)
            {
                entity.Status = BankAccountStatus.Closed;
                entity.LastModifiedBy = closedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task FreezeAsync(int id, string frozenBy, string reason)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == BankAccountStatus.Active)
            {
                entity.Status = BankAccountStatus.Frozen;
                entity.LastModifiedBy = frozenBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task UnfreezeAsync(int id, string unfrozenBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == BankAccountStatus.Frozen)
            {
                entity.Status = BankAccountStatus.Active;
                entity.LastModifiedBy = unfrozenBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task SuspendAsync(int id, string suspendedBy, string reason)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == BankAccountStatus.Active)
            {
                entity.Status = BankAccountStatus.Suspended;
                entity.LastModifiedBy = suspendedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task ReactivateAsync(int id, string reactivatedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status != BankAccountStatus.Closed)
            {
                entity.Status = BankAccountStatus.Active;
                entity.LastModifiedBy = reactivatedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task<IReadOnlyList<BankStatementDto>> GetStatementHistoryAsync(int accountId)
        {
            var statements = await _statementRepository.ListAllAsync();
            return statements
                .Where(s => s.BankAccountId == accountId)
                .OrderByDescending(s => s.StatementDate)
                .Select(s => new BankStatementDto
                {
                    Id = s.Id,
                    BankAccountId = s.BankAccountId,
                    StatementDate = s.StatementDate,
                    OpeningBalance = s.OpeningBalance,
                    ClosingBalance = s.ClosingBalance,
                    StatementFile = s.StatementFile,
                    IsReconciled = s.IsReconciled,
                    ReconciledBy = s.ReconciledBy,
                    ReconciledDate = s.ReconciledDate
                })
                .ToList();
        }

        public async Task<IReadOnlyList<BankTransactionDto>> GetTransactionHistoryAsync(int accountId)
        {
            // This would typically query a bank transaction table
            // For now, returning empty list as placeholder
            return new List<BankTransactionDto>();
        }

        public async Task<GeneralJournalDto> GenerateDepositJournalAsync(int transactionId, string createdBy)
        {
            // This would generate a journal entry for bank deposit
            // Implementation depends on how bank transactions are stored
            throw new NotImplementedException("Bank deposit journal generation not implemented yet");
        }

        public async Task<GeneralJournalDto> GenerateWithdrawalJournalAsync(int transactionId, string createdBy)
        {
            // This would generate a journal entry for bank withdrawal
            // Implementation depends on how bank transactions are stored
            throw new NotImplementedException("Bank withdrawal journal generation not implemented yet");
        }

        // Bank statement management methods
        public async Task<BankStatementDto> GetStatementByIdAsync(int statementId)
        {
            var statement = await _statementRepository.GetByIdAsync(statementId);
            if (statement == null) throw new Exception("Bank statement not found");

            return new BankStatementDto
            {
                Id = statement.Id,
                BankAccountId = statement.BankAccountId,
                StatementDate = statement.StatementDate,
                OpeningBalance = statement.OpeningBalance,
                ClosingBalance = statement.ClosingBalance,
                StatementFile = statement.StatementFile,
                IsReconciled = statement.IsReconciled,
                ReconciledBy = statement.ReconciledBy,
                ReconciledDate = statement.ReconciledDate
            };
        }

        public async Task<BankStatementDto> AddStatementAsync(CreateBankStatementDto statementDto, string createdBy)
        {
            var statement = new BankStatement
            {
                BankAccountId = statementDto.BankAccountId,
                StatementDate = statementDto.StatementDate,
                OpeningBalance = statementDto.OpeningBalance,
                ClosingBalance = statementDto.ClosingBalance,
                StatementFile = statementDto.StatementFile,
                IsReconciled = false,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _statementRepository.AddAsync(statement);

            return new BankStatementDto
            {
                Id = statement.Id,
                BankAccountId = statement.BankAccountId,
                StatementDate = statement.StatementDate,
                OpeningBalance = statement.OpeningBalance,
                ClosingBalance = statement.ClosingBalance,
                StatementFile = statement.StatementFile,
                IsReconciled = statement.IsReconciled,
                ReconciledBy = statement.ReconciledBy,
                ReconciledDate = statement.ReconciledDate
            };
        }

        public async Task UpdateStatementAsync(int statementId, UpdateBankStatementDto statementDto, string modifiedBy)
        {
            var statement = await _statementRepository.GetByIdAsync(statementId);
            if (statement == null) throw new Exception("Bank statement not found");

            statement.StatementDate = statementDto.StatementDate;
            statement.OpeningBalance = statementDto.OpeningBalance;
            statement.ClosingBalance = statementDto.ClosingBalance;
            statement.StatementFile = statementDto.StatementFile;
            statement.IsReconciled = statementDto.IsReconciled;
            statement.LastModifiedBy = modifiedBy;
            statement.LastModifiedAt = DateTime.UtcNow;

            await _statementRepository.UpdateAsync(statement);
        }

        public async Task DeleteStatementAsync(int statementId)
        {
            var statement = await _statementRepository.GetByIdAsync(statementId);
            if (statement == null) throw new Exception("Bank statement not found");

            await _statementRepository.DeleteAsync(statement);
        }
        #endregion

        #region IGenericService<BankReconciliation> Implementation
        async Task<IReadOnlyList<BankReconciliationDto>> IGenericService<BankReconciliation, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto>.GetAllAsync()
        {
            var entities = await _reconciliationRepository.ListAllAsync();
            return entities.Select(e => new BankReconciliationDto
            {
                Id = e.Id,
                BankAccountId = e.BankAccountId,
                StatementDate = e.StatementDate,
                StatementBalance = e.StatementBalance,
                BookBalance = e.BookBalance,
                Difference = e.Difference,
                Status = e.Status,
                ReconciledDate = e.ReconciledDate,
                Notes = e.Notes,
                IsBalanced = e.IsBalanced,
                AbsoluteDifference = Math.Abs(e.Difference)
            }).ToList();
        }

        async Task<BankReconciliationDto?> IGenericService<BankReconciliation, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto>.GetByIdAsync(int id)
        {
            var e = await _reconciliationRepository.GetByIdAsync(id);
            if (e == null) return null;
            return new BankReconciliationDto
            {
                Id = e.Id,
                BankAccountId = e.BankAccountId,
                StatementDate = e.StatementDate,
                StatementBalance = e.StatementBalance,
                BookBalance = e.BookBalance,
                Difference = e.Difference,
                Status = e.Status,
                ReconciledDate = e.ReconciledDate,
                Notes = e.Notes,
                IsBalanced = e.IsBalanced,
                AbsoluteDifference = Math.Abs(e.Difference)
            };
        }

        async Task<BankReconciliationDto> IGenericService<BankReconciliation, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto>.CreateAsync(CreateBankReconciliationDto dto, string createdBy)
        {
            var entity = new BankReconciliation
            {
                BankAccountId = dto.BankAccountId,
                StatementDate = dto.StatementDate,
                StatementBalance = dto.StatementBalance,
                BookBalance = dto.BookBalance,
                Notes = dto.Notes,
                Status = ReconciliationStatus.Open
            };
            await _reconciliationRepository.AddAsync(entity);
            return (await ((IGenericService<BankReconciliation, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto>)this).GetByIdAsync(entity.Id))!;
        }

        async Task IGenericService<BankReconciliation, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto>.UpdateAsync(int id, UpdateBankReconciliationDto dto, string modifiedBy)
        {
            var e = await _reconciliationRepository.GetByIdAsync(id);
            if (e != null)
            {
                if (dto.Status.HasValue) e.Status = dto.Status.Value;
                if (dto.ReconciledDate.HasValue) e.ReconciledDate = dto.ReconciledDate.Value;
                if (dto.Notes != null) e.Notes = dto.Notes;
                await _reconciliationRepository.UpdateAsync(e);
            }
        }

        async Task IGenericService<BankReconciliation, BankReconciliationDto, CreateBankReconciliationDto, UpdateBankReconciliationDto>.DeleteAsync(int id)
        {
            var e = await _reconciliationRepository.GetByIdAsync(id);
            if (e != null) await _reconciliationRepository.DeleteAsync(e);
        }
        #endregion
    }
}