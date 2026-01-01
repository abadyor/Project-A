using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PermissionsController : BaseController<Permission, PermissionDto, CreatePermissionDto, UpdatePermissionDto>
    {
        public PermissionsController(IGenericService<Permission, PermissionDto, CreatePermissionDto, UpdatePermissionDto> service) : base(service)
        {
        }
    }
}









