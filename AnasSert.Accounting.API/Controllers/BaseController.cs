using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController<TEntity, TDto, TCreateDto, TUpdateDto> : ControllerBase
        where TEntity : BaseEntity
    {
        protected readonly IGenericService<TEntity, TDto, TCreateDto, TUpdateDto> _service;

        protected BaseController(IGenericService<TEntity, TDto, TCreateDto, TUpdateDto> service)
        {
            _service = service;
        }

        [HttpGet]
        public virtual async Task<ActionResult<IReadOnlyList<TDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public virtual async Task<ActionResult<TDto>> GetById(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        [HttpPost]
        public virtual async Task<ActionResult<TDto>> Create(TCreateDto createDto)
        {
            var userId = "System"; // Default user for base implementation
            var dto = await _service.CreateAsync(createDto, userId);
            // Typically would return CreatedAtAction but simplified for now
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public virtual async Task<IActionResult> Update(int id, TUpdateDto updateDto)
        {
            try
            {
                var userId = "System"; // Default user for base implementation
                await _service.UpdateAsync(id, updateDto, userId);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
