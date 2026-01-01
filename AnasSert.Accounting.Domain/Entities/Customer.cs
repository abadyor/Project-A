using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum CustomerType
    {
        Individual,
        Company,
        Government,
        Foreign
    }

    public class Customer : BaseEntity
    {
        public string CustomerCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerNameAR { get; set; } = string.Empty;
        public CustomerType CustomerType { get; set; }
        public string? TaxNumber { get; set; }
        public string? TaxCardNumber { get; set; }
        public string? CommercialRegister { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public decimal CreditLimit { get; set; } = 0;
        public decimal CurrentBalance { get; set; } = 0;
        public int PaymentTerms { get; set; } = 30;
        public bool IsActive { get; set; } = true;

        public ICollection<Project> Projects { get; set; } = new List<Project>();
        public ICollection<CustomerInvoice> Invoices { get; set; } = new List<CustomerInvoice>();
    }
}
