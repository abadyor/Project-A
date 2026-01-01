using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Application.Interfaces
{
    public interface IGenericService<TEntity, TDto, TCreateDto, TUpdateDto>
        where TEntity : BaseEntity
    {
        Task<IReadOnlyList<TDto>> GetAllAsync();
        Task<TDto?> GetByIdAsync(int id);
        Task<TDto> CreateAsync(TCreateDto createDto, string createdBy);
        Task UpdateAsync(int id, TUpdateDto updateDto, string modifiedBy);
        Task DeleteAsync(int id);
    }
}
