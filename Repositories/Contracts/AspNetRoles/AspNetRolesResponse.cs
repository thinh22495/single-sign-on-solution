
using Models.Entities;

namespace Repositories.Contracts
{
    public class AspNetRolesResponse : AspNetRoles
    {
        public int STT { get; set; }
    }
    public class AspNetRolesPagingResponse : BaseResponse<AspNetRolesResponse>
    {

    }
    public class AspNetRolesPagingRequest : BaseRequest
    {

    }
}
