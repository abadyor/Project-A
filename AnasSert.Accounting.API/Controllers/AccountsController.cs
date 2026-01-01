using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : BaseController<ChartOfAccount, ChartOfAccountDto, CreateChartOfAccountDto, UpdateChartOfAccountDto>
    {
        public AccountsController(IChartOfAccountService service) : base(service)
        {
        }
    }
}
