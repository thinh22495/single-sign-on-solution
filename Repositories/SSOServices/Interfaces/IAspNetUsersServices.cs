using Models.Entities;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repositories.SSOServices.Interfaces
{
    public interface IAspNetUsersServices
    {
        Task<AspNetUsersPagingResponse> GetList(AspNetUsersPagingRequest request);
        Task<AspNetUsersPagingResponse> GetListByOrgID(Guid OrgID);
        Task<AspNetUsersPagingResponse> GetListByOrgParentID(Guid OrgParentID);
        Task<List<AspNetUsersResponse>> GetListAdmin();
        Task<List<AspNetUsersResponse>> GetListAdminByOrgParentID(Guid OrgParentId);
        Task<AspNetUsersResponse> GetById(string id);
        Task<Response> Insert(AspNetUsersResponse request);
        Task<int> InsertClaim(AspNetUsersResponse request);
        Task<int> Update(AspNetUsersResponse request);
        Task<int> Delete(AspNetUsers request);
        Task<Response> ChangePassword(AspNetUsersResponse request);
        Task<Response> ResetPassword(AspNetUsersResponse request);
        Task<Response> ChangeEmail(AspNetUsersResponse request);
        Task<AspNetUsersResponse> GetByEmail(string email);
        Task<AspNetUsersResponse> GetByEmailOrUserName(string value);
        Task<ForgotPassword> GeneratorForgotPassword(AspNetUsersResponse user, int maxSubmit);
        Task<Response> CheckExpireTokenForgetPassword(string token);
        Task<Response> ResetPasswordToken(AspNetUserForgetPassword request);
        Task<int> CountByOrgParentId(Guid org_parent_id);
    }
}
