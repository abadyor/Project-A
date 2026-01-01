using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : BaseController<Supplier, SupplierDto, CreateSupplierDto, UpdateSupplierDto>
    {
        public SuppliersController(ISupplierService service) : base(service)
        {
        }
    }
}
