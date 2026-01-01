using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public class UserRole : BaseEntity
    {
        public int UserId { get; set; }
        public User? User { get; set; }
        
        public int RoleId { get; set; }
        public Role? Role { get; set; }
        
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public bool IsActive { get; set; } = true;
        public DateTime? AssignedDate { get; set; } = DateTime.UtcNow;
    }
}









