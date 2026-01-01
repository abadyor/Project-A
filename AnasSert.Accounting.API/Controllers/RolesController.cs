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
    public class RolesController : BaseController<Role, RoleDto, CreateRoleDto, UpdateRoleDto>
    {
        public RolesController(IGenericService<Role, RoleDto, CreateRoleDto, UpdateRoleDto> service) : base(service)
        {
        }
    }
}









