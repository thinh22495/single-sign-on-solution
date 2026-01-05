using Models.Entities;
using Repositories.Contracts;
using System;
using System.Threading.Tasks;

namespace SSO.ApiServices
{
    public interface IAspNetUsersService
    {
        Task<AspNetUsersPagingResponse> GetList(AspNetUsersPagingRequest request);
        Task<AspNetUsersResponse> GetById(string id);
        Task<int> Insert(AspNetUsersResponse request);
        Task<int> Update(AspNetUsersResponse request);
        Task<int> Delete(AspNetUsers request);
        Task<Response> ForgotPassword(string value, string externalUrl);
        Task<Response> CheckExpireTokenForgetPassword(string token);
        Task<Response> GetOrgParentUser(Guid org_parent_id);
        Task<Response> GetOrgUser(Guid org_id);
        Task<Response> ResetPasswordToken(AspNetUserForgetPassword objForgetPassword);
       
    }
}
