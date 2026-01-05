using Models.Entities;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSO.ApiServices
{
    public interface IAspNetUserRolesService
    {
        Task<AspNetUserRolesPagingResponse> getUserInRole(AspNetUserRolesPagingRequest request);
        Task<AspNetUserRolesPagingResponse> getUserNotInRole(AspNetUserRolesPagingRequest request);
        Task<int> inserts(AspNetUserRolesRequest request);
        Task<int> deletes(AspNetUserRolesRequest request);
    }
}
