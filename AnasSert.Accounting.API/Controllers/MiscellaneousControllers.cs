using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    public class EntryRelationshipsController : BaseController<EntryRelationship, EntryRelationshipDto, EntryRelationshipDto, EntryRelationshipDto>
    {
        public EntryRelationshipsController(IEntryRelationshipService service) : base(service) { }
    }

    public class InvoiceTaxesController : BaseController<InvoiceTax, InvoiceTaxDto, InvoiceTaxDto, InvoiceTaxDto>
    {
        public InvoiceTaxesController(IInvoiceTaxService service) : base(service) { }
    }

    public class CostAllocationDetailsController : BaseController<CostAllocationDetail, CostAllocationDetailDto, CostAllocationDetailDto, CostAllocationDetailDto>
    {
        public CostAllocationDetailsController(ICostAllocationDetailService service) : base(service) { }
    }
}
