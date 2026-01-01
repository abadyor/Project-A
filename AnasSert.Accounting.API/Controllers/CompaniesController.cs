using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnasSert.Accounting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompaniesController : BaseController<Company, CompanyDto, CreateCompanyDto, UpdateCompanyDto>
    {
        public CompaniesController(ICompanyService service) : base(service)
        {
        }

        [HttpGet]
        public override async Task<ActionResult<IReadOnlyList<CompanyDto>>> GetAll()
        {
            return await base.GetAll();
        }

        [HttpGet("{id}")]
        public override async Task<ActionResult<CompanyDto>> GetById(int id)
        {
            return await base.GetById(id);
        }

        [HttpPost]
        public override async Task<ActionResult<CompanyDto>> Create(CreateCompanyDto createDto)
        {
            return await base.Create(createDto);
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Update(int id, UpdateCompanyDto updateDto)
        {
            return await base.Update(id, updateDto);
        }

        [HttpDelete("{id}")]
        public override async Task<IActionResult> Delete(int id)
        {
            return await base.Delete(id);
        }
    }
}
