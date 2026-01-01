using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChartOfAccountsController : BaseController<ChartOfAccount, ChartOfAccountDto, CreateChartOfAccountDto, UpdateChartOfAccountDto>
    {
        public ChartOfAccountsController(IChartOfAccountService service) : base(service)
        {
        }
    }
}
