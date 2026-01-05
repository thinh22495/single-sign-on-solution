using Utilities;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Models.Entities;
using Repositories.Contracts;

namespace SSO.ApiServices
{
    public class AspNetUsersService : IAspNetUsersService
    {
        private readonly IApiUrlConfiguration _apiUrl;
        public AspNetUsersService(IApiUrlConfiguration apiUrl)
        {
            _apiUrl = apiUrl;
        }
        public async Task<AspNetUsersPagingResponse> GetList(AspNetUsersPagingRequest request)
        {
            try
            {
                AspNetUsersPagingResponse result = new AspNetUsersPagingResponse();
                Response response = await RestfulApi<Response>.PostAsync("api/user/list", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<AspNetUsersPagingResponse>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUsersService error: {ex.Message}");
                return new AspNetUsersPagingResponse();
            }
        }

        public async Task<AspNetUsersResponse> GetById(string id)
        {
            try
            {
                AspNetUsersResponse result = new AspNetUsersResponse();
                if (string.IsNullOrEmpty(id))
                {
                    return result;
                }
                Response response = await RestfulApi<Response>.GetAsync($"api/user/detail?id={id}", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<AspNetUsersResponse>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUsersService error: {ex.Message}");
                return null;
            }
        }
        public async Task<int> Insert(AspNetUsersResponse request)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/user/insert", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUsersService error: {ex.Message}");
                return 0;
            }
        }
        public async Task<int> Update(AspNetUsersResponse request)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/user/update", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUsersService error: {ex.Message}");
                return 0;
                throw;
            }
        }
        public async Task<int> Delete(AspNetUsers request)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/user/delete", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUsersService error: {ex.Message}");
                return 0;
                throw;
            }
        }
        public async Task<Response> ForgotPassword(string value, string externalUrl)
        {
            try
            {
                Response response = await RestfulApi<Response>.PutAsync($"api/user/forgot-password?value={value}&externalUrl={externalUrl}", null, _apiUrl.GetApiUrlSSO());
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUsersService error: {ex.Message}");
                return new Response() { code = ResponseCode.ERROR, message = ResponseDetail.ERRORDETAIL};
                throw;
            }
        }
        public async Task<Response> CheckExpireTokenForgetPassword(string token)
        {
            try
            {
                Response response = await RestfulApi<Response>.PutAsync($"api/user/check-expire-token-forgot-password?token={token}", null, _apiUrl.GetApiUrlSSO());
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUsersService error: {ex.Message}");
                return new Response() { code = ResponseCode.ERROR, message = ResponseDetail.ERRORDETAIL };
                throw;
            }
        }
        public async Task<Response> ResetPasswordToken(AspNetUserForgetPassword objForgetPassword)
        {
            try
            {
                Response response = await RestfulApi<Response>.PutAsync($"api/user/reset-password-token", objForgetPassword, _apiUrl.GetApiUrlSSO());
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUsersService error: {ex.Message}");
                return new Response() { code = ResponseCode.ERROR, message = ResponseDetail.ERRORDETAIL };
                throw;
            }
        }
        public async Task<Response> GetOrgUser(Guid org_id)
        {
            try
            {
                Response response = await RestfulApi<Response>.PutAsync($"accounting/organization/check-group-info/{org_id}", null, _apiUrl.GetApiUrlGateway());
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUsersService error: {ex.Message}");
                return new Response() { code = ResponseCode.ERROR, message = ResponseDetail.ERRORDETAIL };
                throw;
            }
        }
        public async Task<Response> GetOrgParentUser(Guid org_parent_id)
        {
            try
            {
                Response response = await RestfulApi<Response>.PutAsync($"sysadmin/organization/get-group/{org_parent_id}", null, _apiUrl.GetApiUrlGateway());
                return response;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUsersService error: {ex.Message}");
                return new Response() { code = ResponseCode.ERROR, message = ResponseDetail.ERRORDETAIL };
                throw;
            }
        }
    }
}
