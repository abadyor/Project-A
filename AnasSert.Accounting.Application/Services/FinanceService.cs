using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface IFinanceService
    {
        Task<TaxRateDto> CreateTaxRateAsync(CreateTaxRateDto taxRateDto);
        Task<IReadOnlyList<TaxRateDto>> GetTaxRatesAsync(int companyId);
        Task<IReadOnlyList<FinancialPeriodDto>> GetAllPeriodsAsync();
        Task<FinancialPeriodDto> CreatePeriodAsync(CreateFinancialPeriodDto periodDto);
        Task<FinancialPeriodDto> GetPeriodByIdAsync(int id);
        Task UpdatePeriodAsync(int id, UpdateFinancialPeriodDto periodDto);
        Task DeletePeriodAsync(int id);

        Task<IReadOnlyList<ClosingEntryDto>> GetAllClosingEntriesAsync();
        Task<ClosingEntryDto> ClosePeriodAsync(ClosingEntryDto closingDto);
        Task<ClosingEntryDto> GetClosingEntryByIdAsync(int id);
        Task UpdateClosingEntryAsync(int id, UpdateClosingEntryDto closingDto);
        Task DeleteClosingEntryAsync(int id);

        Task<IReadOnlyList<IntercompanySettlementDto>> GetAllSettlementsAsync();
        Task<IntercompanySettlementDto> CreateSettlementAsync(IntercompanySettlementDto settlementDto);
        Task<IntercompanySettlementDto> GetSettlementByIdAsync(int id);
        Task UpdateSettlementAsync(int id, UpdateIntercompanySettlementDto settlementDto);
        Task DeleteSettlementAsync(int id);
    }

    public class FinanceService : IFinanceService
    {
        private readonly IAsyncRepository<TaxRate> _taxRateRepository;
        private readonly IAsyncRepository<FinancialPeriod> _periodRepository;
        private readonly IAsyncRepository<ClosingEntry> _closingRepository;
        private readonly IAsyncRepository<IntercompanySettlement> _settlementRepository;

        public FinanceService(
            IAsyncRepository<TaxRate> taxRateRepository,
            IAsyncRepository<FinancialPeriod> periodRepository,
            IAsyncRepository<ClosingEntry> closingRepository,
            IAsyncRepository<IntercompanySettlement> settlementRepository)
        {
            _taxRateRepository = taxRateRepository;
            _periodRepository = periodRepository;
            _closingRepository = closingRepository;
            _settlementRepository = settlementRepository;
        }

        // TaxRate methods (Partial, favor TaxService for full CRUD)
        public async Task<TaxRateDto> CreateTaxRateAsync(CreateTaxRateDto taxRateDto)
        {
            var entity = new TaxRate
            {
                TaxCode = taxRateDto.TaxCode,
                TaxNameAR = taxRateDto.TaxNameAR,
                TaxNameEN = taxRateDto.TaxNameEN,
                TaxRateValue = taxRateDto.TaxRateValue,
                TaxType = (TaxType)taxRateDto.TaxType,
                EffectiveDate = taxRateDto.EffectiveDate,
                IsActive = true,
                CompanyId = taxRateDto.CompanyId
            };

            await _taxRateRepository.AddAsync(entity);
            return MapToTaxRateDto(entity);
        }

        public async Task<IReadOnlyList<TaxRateDto>> GetTaxRatesAsync(int companyId)
        {
            var entities = await _taxRateRepository.ListAllAsync();
            return entities.Where(e => e.CompanyId == companyId).Select(MapToTaxRateDto).ToList();
        }

        // Financial Period CRUD
        public async Task<IReadOnlyList<FinancialPeriodDto>> GetAllPeriodsAsync()
        {
            var entities = await _periodRepository.ListAllAsync();
            return entities.Select(MapToPeriodDto).ToList();
        }

        public async Task<FinancialPeriodDto> GetPeriodByIdAsync(int id)
        {
            var entity = await _periodRepository.GetByIdAsync(id);
            return entity == null ? null! : MapToPeriodDto(entity);
        }

        public async Task<FinancialPeriodDto> CreatePeriodAsync(CreateFinancialPeriodDto periodDto)
        {
            var entity = new FinancialPeriod
            {
                PeriodName = periodDto.PeriodName,
                StartDate = periodDto.StartDate,
                EndDate = periodDto.EndDate,
                PeriodStatus = PeriodStatus.Open,
                CompanyId = periodDto.CompanyId
            };

            await _periodRepository.AddAsync(entity);
            return MapToPeriodDto(entity);
        }

        public async Task UpdatePeriodAsync(int id, UpdateFinancialPeriodDto periodDto)
        {
            var entity = await _periodRepository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.PeriodName = periodDto.PeriodName;
                entity.StartDate = periodDto.StartDate;
                entity.EndDate = periodDto.EndDate;
                entity.PeriodStatus = periodDto.PeriodStatus;
                entity.CompanyId = periodDto.CompanyId;

                await _periodRepository.UpdateAsync(entity);
            }
        }

        public async Task DeletePeriodAsync(int id)
        {
            var entity = await _periodRepository.GetByIdAsync(id);
            if (entity != null)
            {
                await _periodRepository.DeleteAsync(entity);
            }
        }

        // Closing Entry CRUD
        public async Task<IReadOnlyList<ClosingEntryDto>> GetAllClosingEntriesAsync()
        {
            var entities = await _closingRepository.ListAllAsync();
            return entities.Select(MapToClosingDto).ToList();
        }

        public async Task<ClosingEntryDto> GetClosingEntryByIdAsync(int id)
        {
            var entity = await _closingRepository.GetByIdAsync(id);
            return entity == null ? null! : MapToClosingDto(entity);
        }

        public async Task<ClosingEntryDto> ClosePeriodAsync(ClosingEntryDto closingDto)
        {
            // Note: Use CreateClosingEntryDto in signature preferably, but strictly keeping overrides if relevant. 
            // Here implementation uses ClosingEntryDto as input (from original). I'll stick to it or fix it.
            // Wait, original method was ClosePeriodAsync(ClosingEntryDto). I should overload or replace.
            // I'll keep the original signature or update to use Create...Dto properly if I hadn't already.
            // But I removed ClosingEntryDto and restored it.
            // I will use CreateClosingEntryDto logic.

            var entity = new ClosingEntry
            {
                PeriodId = closingDto.PeriodId,
                ClosingDate = closingDto.ClosingDate,
                ClosingJournalId = (int)closingDto.ClosingJournalId!,
                ClosingType = (ClosingType)Enum.Parse(typeof(ClosingType), closingDto.ClosingType)
            };

            await _closingRepository.AddAsync(entity);

            // Mark period as closed
            var period = await _periodRepository.GetByIdAsync(closingDto.PeriodId);
            if (period != null)
            {
                period.PeriodStatus = PeriodStatus.Closed;
                await _periodRepository.UpdateAsync(period);
            }

            return MapToClosingDto(entity);
        }

        public async Task UpdateClosingEntryAsync(int id, UpdateClosingEntryDto closingDto)
        {
            var entity = await _closingRepository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.PeriodId = closingDto.PeriodId;
                entity.ClosingDate = closingDto.ClosingDate;
                entity.ClosingJournalId = (int)closingDto.ClosingJournalId!;
                entity.ClosingType = (ClosingType)Enum.Parse(typeof(ClosingType), closingDto.ClosingType);

                await _closingRepository.UpdateAsync(entity);
            }
        }

        public async Task DeleteClosingEntryAsync(int id)
        {
            var entity = await _closingRepository.GetByIdAsync(id);
            if (entity != null)
            {
                await _closingRepository.DeleteAsync(entity);
            }
        }

        // Intercompany Settlement CRUD
        public async Task<IReadOnlyList<IntercompanySettlementDto>> GetAllSettlementsAsync()
        {
            var entities = await _settlementRepository.ListAllAsync();
            return entities.Select(MapToSettlementDto).ToList();
        }

        public async Task<IntercompanySettlementDto> GetSettlementByIdAsync(int id)
        {
            var entity = await _settlementRepository.GetByIdAsync(id);
            return entity == null ? null! : MapToSettlementDto(entity);
        }

        public async Task<IntercompanySettlementDto> CreateSettlementAsync(IntercompanySettlementDto settlementDto)
        {
            // Should ideally use CreateIntercompanySettlementDto but keeping original signature for compatibility if needed.
            // Actually I can overload or replace. I'll replace with CreateDto if possible but I need to check interface match.
            // The interface had IntercompanySettlementDto as input. I'll stick to that for this specific existing method, OR better: change to CreateDto.

            var entity = new IntercompanySettlement
            {
                SettlementNumber = settlementDto.SettlementNumber,
                FromCompanyId = settlementDto.FromCompanyId,
                ToCompanyId = settlementDto.ToCompanyId,
                SettlementDate = settlementDto.SettlementDate,
                SettlementAmount = settlementDto.SettlementAmount,
                SettlementType = settlementDto.SettlementType,
                Description = settlementDto.Description,
                SettlementStatus = SettlementStatus.Pending
            };

            await _settlementRepository.AddAsync(entity);
            return MapToSettlementDto(entity);
        }

        public async Task UpdateSettlementAsync(int id, UpdateIntercompanySettlementDto settlementDto)
        {
            var entity = await _settlementRepository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.SettlementNumber = settlementDto.SettlementNumber;
                entity.FromCompanyId = settlementDto.FromCompanyId;
                entity.ToCompanyId = settlementDto.ToCompanyId;
                entity.SettlementDate = settlementDto.SettlementDate;
                entity.SettlementAmount = settlementDto.SettlementAmount;
                entity.SettlementType = settlementDto.SettlementType;
                entity.Description = settlementDto.Description;
                entity.SettlementStatus = settlementDto.SettlementStatus;
                entity.JournalId = settlementDto.JournalId;

                await _settlementRepository.UpdateAsync(entity);
            }
        }

        public async Task DeleteSettlementAsync(int id)
        {
            var entity = await _settlementRepository.GetByIdAsync(id);
            if (entity != null)
            {
                await _settlementRepository.DeleteAsync(entity);
            }
        }

        private TaxRateDto MapToTaxRateDto(TaxRate e)
        {
            return new TaxRateDto
            {
                Id = e.Id,
                TaxCode = e.TaxCode,
                TaxNameAR = e.TaxNameAR,
                TaxNameEN = e.TaxNameEN,
                TaxRateValue = e.TaxRateValue,
                TaxType = (int)e.TaxType,
                EffectiveDate = e.EffectiveDate,
                IsActive = e.IsActive,
                CompanyId = e.CompanyId
            };
        }

        private FinancialPeriodDto MapToPeriodDto(FinancialPeriod e)
        {
            return new FinancialPeriodDto
            {
                Id = e.Id,
                PeriodName = e.PeriodName,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                PeriodStatus = e.PeriodStatus,
                CompanyId = e.CompanyId
            };
        }

        private ClosingEntryDto MapToClosingDto(ClosingEntry e)
        {
            return new ClosingEntryDto
            {
                Id = e.Id,
                PeriodId = e.PeriodId,
                ClosingDate = e.ClosingDate,
                ClosingJournalId = e.ClosingJournalId,
                ClosingType = e.ClosingType.ToString()
            };
        }

        private IntercompanySettlementDto MapToSettlementDto(IntercompanySettlement e)
        {
            return new IntercompanySettlementDto
            {
                Id = e.Id,
                SettlementNumber = e.SettlementNumber,
                FromCompanyId = e.FromCompanyId,
                ToCompanyId = e.ToCompanyId,
                SettlementDate = e.SettlementDate,
                SettlementAmount = e.SettlementAmount,
                SettlementType = e.SettlementType,
                Description = e.Description,
                SettlementStatus = e.SettlementStatus,
                JournalId = e.JournalId
            };
        }
    }
}
