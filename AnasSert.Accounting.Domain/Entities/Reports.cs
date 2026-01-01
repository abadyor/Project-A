using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum ReportCategory
    {
        Financial,
        Customers,
        Suppliers,
        Projects,
        Tax,
        Inventory,
        Assets,
        Payroll,
        HR,
        Banking
    }

    public enum ReportType
    {
        Summary,
        Detail,
        Analysis,
        Comparison,
        Financial
    }

    public enum ParameterType
    {
        Date,
        Number,
        Text,
        Dropdown,
        Boolean
    }

    public class ReportDefinition : BaseEntity
    {
        public string ReportCode { get; set; } = string.Empty;
        public string ReportNameAR { get; set; } = string.Empty;
        public string? ReportNameEN { get; set; }
        public ReportCategory ReportCategory { get; set; }
        public ReportType ReportType { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public ICollection<ReportParameter> Parameters { get; set; } = new List<ReportParameter>();
        public ICollection<ReportHistory> History { get; set; } = new List<ReportHistory>();
    }

    public class ReportParameter : BaseEntity
    {
        public int ReportDefinitionId { get; set; }
        public ReportDefinition? ReportDefinition { get; set; }

        public string ParameterName { get; set; } = string.Empty;
        public ParameterType ParameterType { get; set; }
        public string? ParameterLabelAR { get; set; }
        public string? ParameterLabelEN { get; set; }
        public bool IsRequired { get; set; } = true;
        public string? DefaultValue { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }

    public class ReportHistory : BaseEntity
    {
        public int ReportDefinitionId { get; set; }
        public ReportDefinition? ReportDefinition { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        public string UserId { get; set; } = string.Empty; // Changed to string to match identity UserID
        public string? ParametersJSON { get; set; }
        public DateTime GeneratedDate { get; set; } = DateTime.UtcNow;
        public string? FilePath { get; set; }
    }
}
