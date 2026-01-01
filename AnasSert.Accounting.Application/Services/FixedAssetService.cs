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
    public interface IFixedAssetService : IGenericService<FixedAsset, FixedAssetDto, CreateFixedAssetDto, UpdateFixedAssetDto>
    {
        Task<FixedAssetDto> CreateAsync(CreateFixedAssetDto createDto, string createdBy);
        Task UpdateAsync(int id, UpdateFixedAssetDto updateDto, string modifiedBy);
        Task TransferAsync(int id, int newCostCenterId, string transferredBy);
        Task MaintenanceAsync(int id, string maintenanceBy, string notes);
        Task DisposeAsync(int id, string disposedBy, string reason);
        Task SellAsync(int id, decimal salePrice, string soldBy);
        Task CalculateDepreciationAsync(int id, DateTime calculationDate, string calculatedBy);
        Task<GeneralJournalDto> GeneratePurchaseJournalAsync(int id, string createdBy);
        Task<GeneralJournalDto> GenerateDepreciationJournalAsync(int id, DateTime depreciationDate, decimal depreciationAmount, string createdBy);
        Task<IReadOnlyList<AssetDepreciationDto>> GetDepreciationHistoryAsync(int id);

        // Depreciation management methods
        Task<IReadOnlyList<AssetDepreciationDto>> GetDepreciationsByAssetIdAsync(int assetId);
        Task<AssetDepreciationDto> GetDepreciationByIdAsync(int depreciationId);
        Task<AssetDepreciationDto> AddDepreciationAsync(CreateAssetDepreciationDto depreciationDto, string createdBy);
        Task UpdateDepreciationAsync(int depreciationId, UpdateAssetDepreciationDto depreciationDto, string modifiedBy);
        Task DeleteDepreciationAsync(int depreciationId);
    }

    public class FixedAssetService : IFixedAssetService
    {
        private readonly IAsyncRepository<FixedAsset> _repository;
        private readonly IAsyncRepository<AssetDepreciation> _depreciationRepository;
        private readonly IAsyncRepository<GeneralJournal> _journalRepository;
        private readonly IAsyncRepository<EntryDetail> _entryDetailRepository;
        private readonly IGeneralJournalService _journalService;
        private readonly IUnitOfWork _unitOfWork;

        public FixedAssetService(
            IAsyncRepository<FixedAsset> repository,
            IAsyncRepository<AssetDepreciation> depreciationRepository,
            IAsyncRepository<GeneralJournal> journalRepository,
            IAsyncRepository<EntryDetail> entryDetailRepository,
            IGeneralJournalService journalService,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _depreciationRepository = depreciationRepository;
            _journalRepository = journalRepository;
            _entryDetailRepository = entryDetailRepository;
            _journalService = journalService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<FixedAssetDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            var dtos = new List<FixedAssetDto>();

            foreach (var entity in entities)
            {
                var dto = MapToDto(entity);
                dto.DepreciationHistory = await GetDepreciationHistoryAsync(entity.Id);
                dtos.Add(dto);
            }

            return dtos;
        }

        public async Task<FixedAssetDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            var dto = MapToDto(entity);
            dto.DepreciationHistory = await GetDepreciationHistoryAsync(id);
            return dto;
        }

        private FixedAssetDto MapToDto(FixedAsset entity)
        {
            return new FixedAssetDto
            {
                Id = entity.Id,
                AssetCode = entity.AssetCode,
                AssetNameAR = entity.AssetNameAR,
                AssetNameEN = entity.AssetNameEN,
                AssetType = entity.AssetType,
                PurchaseDate = entity.PurchaseDate,
                PurchaseCost = entity.PurchaseCost,
                SalvageValue = entity.SalvageValue,
                UsefulLife = entity.UsefulLife,
                DepreciationMethod = entity.DepreciationMethod,
                CurrentBookValue = entity.CurrentBookValue,
                CompanyId = entity.CompanyId,
                CostCenterId = entity.CostCenterId,
                ProjectId = entity.ProjectId,
                Location = entity.Location,
                Status = entity.Status,
                IsActive = entity.IsActive
            };
        }

        public async Task<FixedAssetDto> CreateAsync(CreateFixedAssetDto createDto, string createdBy)
        {
            var entity = new FixedAsset
            {
                AssetCode = createDto.AssetCode,
                AssetNameAR = createDto.AssetNameAR,
                AssetNameEN = createDto.AssetNameEN,
                AssetType = createDto.AssetType,
                PurchaseDate = createDto.PurchaseDate,
                PurchaseCost = createDto.PurchaseCost,
                SalvageValue = createDto.SalvageValue,
                UsefulLife = createDto.UsefulLife,
                DepreciationMethod = createDto.DepreciationMethod,
                CurrentBookValue = createDto.PurchaseCost,
                CompanyId = createDto.CompanyId,
                CostCenterId = createDto.CostCenterId,
                ProjectId = createDto.ProjectId,
                Location = createDto.Location,
                Status = AssetStatus.Active,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to create fixed asset");
        }

        public async Task UpdateAsync(int id, UpdateFixedAssetDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == AssetStatus.Active)
            {
                entity.AssetNameAR = updateDto.AssetNameAR;
                entity.AssetNameEN = updateDto.AssetNameEN;
                entity.SalvageValue = updateDto.SalvageValue;
                entity.UsefulLife = updateDto.UsefulLife;
                entity.DepreciationMethod = updateDto.DepreciationMethod;
                entity.CostCenterId = updateDto.CostCenterId;
                entity.ProjectId = updateDto.ProjectId;
                entity.Location = updateDto.Location;
                entity.LastModifiedBy = modifiedBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == AssetStatus.Active)
            {
                await _repository.DeleteAsync(entity);
            }
        }

        public async Task TransferAsync(int id, int newCostCenterId, string transferredBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == AssetStatus.Active)
            {
                entity.CostCenterId = newCostCenterId;
                entity.LastModifiedBy = transferredBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task MaintenanceAsync(int id, string maintenanceBy, string notes)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == AssetStatus.Active)
            {
                entity.Status = AssetStatus.UnderMaintenance;
                entity.LastModifiedBy = maintenanceBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task DisposeAsync(int id, string disposedBy, string reason)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.Status = AssetStatus.Disposed;
                entity.LastModifiedBy = disposedBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task SellAsync(int id, decimal salePrice, string soldBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.Status = AssetStatus.Sold;
                entity.LastModifiedBy = soldBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task CalculateDepreciationAsync(int id, DateTime calculationDate, string calculatedBy)
        {
            var asset = await _repository.GetByIdAsync(id);
            if (asset == null || asset.Status != AssetStatus.Active) return;

            var existingDepreciations = await _depreciationRepository.ListAllAsync();
            var lastDepreciation = existingDepreciations
                .Where(d => d.AssetId == id)
                .OrderByDescending(d => d.DepreciationDate)
                .FirstOrDefault();

            decimal accumulatedDepreciation = lastDepreciation?.AccumulatedDepreciation ?? 0;
            decimal depreciableAmount = asset.PurchaseCost - asset.SalvageValue;

            if (accumulatedDepreciation >= depreciableAmount) return;

            decimal monthlyDepreciation = depreciableAmount / (asset.UsefulLife * 12);
            decimal depreciationAmount = monthlyDepreciation;

            // Check if asset has remaining useful life
            int monthsSincePurchase = ((calculationDate.Year - asset.PurchaseDate.Year) * 12) + calculationDate.Month - asset.PurchaseDate.Month;
            int maxMonths = asset.UsefulLife * 12;

            if (monthsSincePurchase >= maxMonths) return;

            // Calculate remaining depreciable amount
            decimal remainingDepreciable = depreciableAmount - accumulatedDepreciation;
            depreciationAmount = Math.Min(depreciationAmount, remainingDepreciable);

            accumulatedDepreciation += depreciationAmount;

            var depreciation = new AssetDepreciation
            {
                AssetId = id,
                DepreciationDate = calculationDate,
                DepreciationAmount = depreciationAmount,
                AccumulatedDepreciation = accumulatedDepreciation
            };

            await _depreciationRepository.AddAsync(depreciation);

            // Update asset book value
            asset.CurrentBookValue = asset.PurchaseCost - accumulatedDepreciation;
            await _repository.UpdateAsync(asset);
        }

        public async Task<GeneralJournalDto> GeneratePurchaseJournalAsync(int id, string createdBy)
        {
            var asset = await _repository.GetByIdAsync(id);
            if (asset == null) throw new Exception("Fixed asset not found");

            // Check if purchase journal already exists
            var existingJournals = await _journalRepository.ListAllAsync();
            if (existingJournals.Any(j => j.ReferenceNumber == asset.AssetCode && j.Type == JournalType.General))
                throw new Exception("Purchase journal already exists for this asset");

            var createJournalDto = new CreateGeneralJournalDto
            {
                JournalNumber = $"FA-PUR-{asset.AssetCode}",
                JournalDate = asset.PurchaseDate,
                CompanyId = asset.CompanyId,
                Description = $"شراء أصل ثابت: {asset.AssetNameAR}",
                Type = JournalType.General,
                ReferenceNumber = asset.AssetCode,
                EntryDetails = new List<CreateEntryDetailDto>
                {
                    // Debit: Fixed Asset account
                    new CreateEntryDetailDto
                    {
                        AccountId = 1201, // Fixed Assets account
                        DebitAmount = asset.PurchaseCost,
                        CreditAmount = 0,
                        Description = $"مدين الأصول الثابتة - {asset.AssetNameAR}"
                    },
                    // Credit: Cash/Bank or Accounts Payable
                    new CreateEntryDetailDto
                    {
                        AccountId = 2001, // Accounts Payable
                        DebitAmount = 0,
                        CreditAmount = asset.PurchaseCost,
                        Description = $"دائن الدائنون - {asset.AssetNameAR}"
                    }
                }
            };

            var journal = await _journalService.CreateAsync(createJournalDto, createdBy);
            return journal;
        }

        public async Task<GeneralJournalDto> GenerateDepreciationJournalAsync(int id, DateTime depreciationDate, decimal depreciationAmount, string createdBy)
        {
            var asset = await _repository.GetByIdAsync(id);
            if (asset == null) throw new Exception("Fixed asset not found");

            var createJournalDto = new CreateGeneralJournalDto
            {
                JournalNumber = $"FA-DEP-{asset.AssetCode}-{depreciationDate:yyyyMM}",
                JournalDate = depreciationDate,
                CompanyId = asset.CompanyId,
                Description = $"إهلاك الأصل الثابت: {asset.AssetNameAR} - {depreciationDate:MMMM yyyy}",
                Type = JournalType.Adjustment,
                ReferenceNumber = $"{asset.AssetCode}-DEP",
                EntryDetails = new List<CreateEntryDetailDto>
                {
                    // Debit: Depreciation Expense
                    new CreateEntryDetailDto
                    {
                        AccountId = 5002, // Depreciation expense account
                        DebitAmount = depreciationAmount,
                        CreditAmount = 0,
                        Description = $"مدين مصروف الإهلاك - {asset.AssetNameAR}"
                    },
                    // Credit: Accumulated Depreciation
                    new CreateEntryDetailDto
                    {
                        AccountId = 1301, // Accumulated depreciation account
                        DebitAmount = 0,
                        CreditAmount = depreciationAmount,
                        Description = $"دائن مجمع الإهلاك - {asset.AssetNameAR}"
                    }
                }
            };

            var journal = await _journalService.CreateAsync(createJournalDto, createdBy);

            // Link journal to depreciation record
            var depreciation = await _depreciationRepository.ListAllAsync();
            var latestDepreciation = depreciation
                .Where(d => d.AssetId == id)
                .OrderByDescending(d => d.DepreciationDate)
                .FirstOrDefault();

            if (latestDepreciation != null)
            {
                latestDepreciation.JournalId = journal.Id;
                await _depreciationRepository.UpdateAsync(latestDepreciation);
            }

            return journal;
        }

        public async Task<IReadOnlyList<AssetDepreciationDto>> GetDepreciationHistoryAsync(int id)
        {
            var depreciations = await _depreciationRepository.ListAllAsync();
            return depreciations
                .Where(d => d.AssetId == id)
                .OrderBy(d => d.DepreciationDate)
                .Select(d => new AssetDepreciationDto
                {
                    Id = d.Id,
                    AssetId = d.AssetId,
                    DepreciationDate = d.DepreciationDate,
                    DepreciationAmount = d.DepreciationAmount,
                    AccumulatedDepreciation = d.AccumulatedDepreciation,
                    JournalId = d.JournalId
                })
                .ToList();
        }

        // Depreciation management methods
        public async Task<IReadOnlyList<AssetDepreciationDto>> GetDepreciationsByAssetIdAsync(int assetId)
        {
            var depreciations = await _depreciationRepository.ListAllAsync();
            return depreciations
                .Where(d => d.AssetId == assetId)
                .OrderBy(d => d.DepreciationDate)
                .Select(d => new AssetDepreciationDto
                {
                    Id = d.Id,
                    AssetId = d.AssetId,
                    DepreciationDate = d.DepreciationDate,
                    DepreciationAmount = d.DepreciationAmount,
                    AccumulatedDepreciation = d.AccumulatedDepreciation,
                    JournalId = d.JournalId
                })
                .ToList();
        }

        public async Task<AssetDepreciationDto> GetDepreciationByIdAsync(int depreciationId)
        {
            var depreciation = await _depreciationRepository.GetByIdAsync(depreciationId);
            if (depreciation == null) throw new Exception("Depreciation record not found");

            return new AssetDepreciationDto
            {
                Id = depreciation.Id,
                AssetId = depreciation.AssetId,
                DepreciationDate = depreciation.DepreciationDate,
                DepreciationAmount = depreciation.DepreciationAmount,
                AccumulatedDepreciation = depreciation.AccumulatedDepreciation,
                JournalId = depreciation.JournalId
            };
        }

        public async Task<AssetDepreciationDto> AddDepreciationAsync(CreateAssetDepreciationDto depreciationDto, string createdBy)
        {
            var depreciation = new AssetDepreciation
            {
                AssetId = depreciationDto.AssetId,
                DepreciationDate = depreciationDto.DepreciationDate,
                DepreciationAmount = depreciationDto.DepreciationAmount,
                AccumulatedDepreciation = depreciationDto.DepreciationAmount, // This should be calculated
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _depreciationRepository.AddAsync(depreciation);

            return new AssetDepreciationDto
            {
                Id = depreciation.Id,
                AssetId = depreciation.AssetId,
                DepreciationDate = depreciation.DepreciationDate,
                DepreciationAmount = depreciation.DepreciationAmount,
                AccumulatedDepreciation = depreciation.AccumulatedDepreciation,
                JournalId = depreciation.JournalId
            };
        }

        public async Task UpdateDepreciationAsync(int depreciationId, UpdateAssetDepreciationDto depreciationDto, string modifiedBy)
        {
            var depreciation = await _depreciationRepository.GetByIdAsync(depreciationId);
            if (depreciation == null) throw new Exception("Depreciation record not found");

            depreciation.DepreciationDate = depreciationDto.DepreciationDate;
            depreciation.DepreciationAmount = depreciationDto.DepreciationAmount;
            depreciation.LastModifiedBy = modifiedBy;
            depreciation.LastModifiedAt = DateTime.UtcNow;

            await _depreciationRepository.UpdateAsync(depreciation);
        }

        public async Task DeleteDepreciationAsync(int depreciationId)
        {
            var depreciation = await _depreciationRepository.GetByIdAsync(depreciationId);
            if (depreciation == null) throw new Exception("Depreciation record not found");

            await _depreciationRepository.DeleteAsync(depreciation);
        }
    }
}