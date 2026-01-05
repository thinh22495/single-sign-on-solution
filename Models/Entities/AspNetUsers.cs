using Microsoft.AspNetCore.Identity;
using System;

namespace Models.Entities
{
    public class AspNetUsers : IdentityUser<string>
    {
        public Guid? OrgId { get; set; }
        public Guid? OrgParentId { get; set; }
        public bool? AdminFlg { get; set; }
        public int? UserType { get; set; }
        public int? UserPermission { get; set; }
        public string Name { get; set; }
        public bool? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? LastAccessed { get; set; }
    }
}
