using Models.Entities;
using Repositories.Contracts;
using System.Threading.Tasks;

namespace Repositories.SSOServices.Interfaces
{
    public interface IAspNetUserRolesServices
    {
        Task<AspNetUserRolesPagingResponse> GetUserInRole(AspNetUserRolesPagingRequest request);
        Task<AspNetUserRolesPagingResponse> GetUserNotInRole(AspNetUserRolesPagingRequest request);
        Task<int> Inserts(AspNetUserRolesRequest request);
        Task<int> Deletes(AspNetUserRolesRequest request);
    }
}
