using Microsoft.AspNetCore.Identity;

namespace Models.Entities
{
    public class AspNetRoles : IdentityRole<string>
    {
        public bool IsDeleted { get; set; }
    }
}
