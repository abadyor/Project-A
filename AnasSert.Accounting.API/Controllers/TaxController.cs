using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    public class TaxController : BaseController<TaxRate, TaxRateDto, CreateTaxRateDto, UpdateTaxRateDto>
    {
        private readonly ITaxService _taxService;

        public TaxController(ITaxService taxService) : base(taxService)
        {
            _taxService = taxService;
        }

        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<IReadOnlyList<TaxRateDto>>> GetByCompany(int companyId)
        {
            return Ok(await _taxService.GetByCompanyIdAsync(companyId));
        }

        // Invoice Tax CRUD (Sub-resource or separate? Service manages it via generic interface?)
        // TaxService implements generic for TaxRate. It doesn't seem to have InvoiceTax methods in interface explicitly unless I added them.
        // Let's check TaxService again if I need InvoiceTax endpoints here.
        // For now, exposing TaxRate CRUD via BaseController is good.
    }
}
