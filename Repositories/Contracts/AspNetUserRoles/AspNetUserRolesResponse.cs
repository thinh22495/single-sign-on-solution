using Models.Entities;

namespace Repositories.Contracts
{
    public class AspNetUserRolesResponse : AspNetUserRoles
    {
        public string UserName { get; set; }
        public string Name { get; set; }
        public string NormalizedName { get; set; }
    }
    public class AspNetUserRolesPagingResponse : BaseResponse<AspNetUserRolesResponse>
    {

    }
    public class AspNetUserRolesPagingRequest : BaseRequest
    {
        public string RoleId { get; set; }
        public string UserId { get; set; }
    }
    public class AspNetUserRolesRequest
    {
        public string UserIds { get; set; }
        public string RoleId { get; set; }
    }
}
