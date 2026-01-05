using Models.Entities;
using Repositories.Contracts;
using System.Threading.Tasks;

namespace SSO.ApiServices
{
    public interface IAspNetRolesService
    {
        Task<AspNetRolesPagingResponse> GetList(AspNetRolesPagingRequest request);
        Task<AspNetRolesResponse> GetById(string id);
        Task<int> Insert(AspNetRolesResponse request);
        Task<int> Update(AspNetRolesResponse request);
        Task<int> Delete(AspNetRoles request);

    }
}
