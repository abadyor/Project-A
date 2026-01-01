using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Application.Services
{
    public interface IAuditService
    {
        Task LogAsync(AuditLog auditLog);
        Task<IReadOnlyList<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterDto filter);
        Task<AuditLogDto> GetAuditLogByIdAsync(int id);
        Task LogEntityChangeAsync<T>(T entity, AuditAction action, string? userId = null, string? oldValues = null, string? newValues = null) where T : class;
    }

    public class AuditService : IAuditService
    {
        private readonly IAsyncRepository<AuditLog> _auditLogRepository;
        private readonly IAsyncRepository<User> _userRepository;
        private readonly IAsyncRepository<Company> _companyRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AuditService(
            IAsyncRepository<AuditLog> auditLogRepository,
            IAsyncRepository<User> userRepository,
            IAsyncRepository<Company> companyRepository,
            IUnitOfWork unitOfWork)
        {
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
            _companyRepository = companyRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task LogAsync(AuditLog auditLog)
        {
            auditLog.ActionDate = DateTime.UtcNow;
            _auditLogRepository.Add(auditLog);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterDto filter)
        {
            var logs = await _auditLogRepository.ListAllAsync();
            var users = await _userRepository.ListAllAsync();
            var companies = await _companyRepository.ListAllAsync();

            var query = logs.AsEnumerable();

            if (filter.UserId.HasValue)
                query = query.Where(l => l.UserId == filter.UserId);

            if (!string.IsNullOrEmpty(filter.EntityType))
                query = query.Where(l => l.EntityType == filter.EntityType);

            if (filter.Action.HasValue)
                query = query.Where(l => l.Action == filter.Action);

            if (filter.CompanyId.HasValue)
                query = query.Where(l => l.CompanyId == filter.CompanyId);

            if (filter.StartDate.HasValue)
                query = query.Where(l => l.ActionDate >= filter.StartDate);

            if (filter.EndDate.HasValue)
                query = query.Where(l => l.ActionDate <= filter.EndDate);

            var result = query
                .OrderByDescending(l => l.ActionDate)
                .Select(log => new AuditLogDto
                {
                    Id = log.Id,
                    UserId = log.UserId,
                    Username = users.FirstOrDefault(u => u.Id == log.UserId)?.Username,
                    EntityType = log.EntityType,
                    EntityId = log.EntityId,
                    Action = log.Action,
                    OldValues = log.OldValues,
                    NewValues = log.NewValues,
                    Changes = log.Changes,
                    CompanyId = log.CompanyId,
                    CompanyName = companies.FirstOrDefault(c => c.Id == log.CompanyId)?.CompanyName,
                    IpAddress = log.IpAddress,
                    UserAgent = log.UserAgent,
                    Description = log.Description,
                    ActionDate = log.ActionDate
                })
                .ToList();

            return result;
        }

        public async Task<AuditLogDto> GetAuditLogByIdAsync(int id)
        {
            var log = await _auditLogRepository.GetByIdAsync(id);
            if (log == null) return null!;

            var user = log.UserId.HasValue ? await _userRepository.GetByIdAsync(log.UserId.Value) : null;
            var company = log.CompanyId.HasValue ? await _companyRepository.GetByIdAsync(log.CompanyId.Value) : null;

            return new AuditLogDto
            {
                Id = log.Id,
                UserId = log.UserId,
                Username = user?.Username,
                EntityType = log.EntityType,
                EntityId = log.EntityId,
                Action = log.Action,
                OldValues = log.OldValues,
                NewValues = log.NewValues,
                Changes = log.Changes,
                CompanyId = log.CompanyId,
                CompanyName = company?.CompanyName,
                IpAddress = log.IpAddress,
                UserAgent = log.UserAgent,
                Description = log.Description,
                ActionDate = log.ActionDate
            };
        }

        public async Task LogEntityChangeAsync<T>(T entity, AuditAction action, string? userId = null, string? oldValues = null, string? newValues = null) where T : class
        {
            var auditLog = new AuditLog
            {
                EntityType = typeof(T).Name,
                Action = action,
                OldValues = oldValues,
                NewValues = newValues,
                Description = $"{action} operation on {typeof(T).Name}",
                ActionDate = DateTime.UtcNow
            };

            if (!string.IsNullOrEmpty(userId) && int.TryParse(userId, out int userIdInt))
            {
                auditLog.UserId = userIdInt;
            }

            // Try to extract entity ID if it's a BaseEntity
            if (entity is BaseEntity baseEntity)
            {
                auditLog.EntityId = baseEntity.Id;
            }

            await LogAsync(auditLog);
        }
    }
}

