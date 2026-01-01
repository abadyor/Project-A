using System;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public class UserPermission : BaseEntity
    {
        public int UserId { get; set; }
        public int PermissionId { get; set; }
        public bool IsGranted { get; set; } = true;

        // Navigation properties
        public User User { get; set; } = null!;
        public Permission Permission { get; set; } = null!;
    }
}