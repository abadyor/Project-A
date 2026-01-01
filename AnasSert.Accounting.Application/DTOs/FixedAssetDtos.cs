using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class FixedAssetDto
    {
        public int Id { get; set; }
        public string AssetCode { get; set; } = string.Empty;
        public string AssetNameAR { get; set; } = string.Empty;
        public string? AssetNameEN { get; set; }
        public AssetType AssetType { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal PurchaseCost { get; set; }
        public decimal SalvageValue { get; set; }
        public int UsefulLife { get; set; }
        public DepreciationMethod DepreciationMethod { get; set; }
        public decimal CurrentBookValue { get; set; }
        public int CompanyId { get; set; }
        public int? CostCenterId { get; set; }
        public int? ProjectId { get; set; }
        public string? Location { get; set; }
        public AssetStatus Status { get; set; }
        public bool IsActive { get; set; }
        public IReadOnlyList<AssetDepreciationDto> DepreciationHistory { get; set; } = new List<AssetDepreciationDto>();
    }

    public class CreateFixedAssetDto
    {
        public string AssetCode { get; set; } = string.Empty;
        public string AssetNameAR { get; set; } = string.Empty;
        public string? AssetNameEN { get; set; }
        public AssetType AssetType { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal PurchaseCost { get; set; }
        public decimal SalvageValue { get; set; }
        public int UsefulLife { get; set; }
        public DepreciationMethod DepreciationMethod { get; set; }
        public int CompanyId { get; set; }
        public int? CostCenterId { get; set; }
        public int? ProjectId { get; set; }
        public string? Location { get; set; }
    }

    public class UpdateFixedAssetDto
    {
        public string AssetNameAR { get; set; } = string.Empty;
        public string? AssetNameEN { get; set; }
        public decimal SalvageValue { get; set; }
        public int UsefulLife { get; set; }
        public DepreciationMethod DepreciationMethod { get; set; }
        public int? CostCenterId { get; set; }
        public int? ProjectId { get; set; }
        public string? Location { get; set; }
    }

    public class AssetDepreciationDto
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public DateTime DepreciationDate { get; set; }
        public decimal DepreciationAmount { get; set; }
        public decimal AccumulatedDepreciation { get; set; }
        public int? JournalId { get; set; }
    }

    public class CreateAssetDepreciationDto
    {
        public int AssetId { get; set; }
        public DateTime DepreciationDate { get; set; }
        public decimal DepreciationAmount { get; set; }
    }

    public class UpdateAssetDepreciationDto
    {
        public DateTime DepreciationDate { get; set; }
        public decimal DepreciationAmount { get; set; }
    }
}