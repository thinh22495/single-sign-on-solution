using Utilities;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Repositories.Contracts;

namespace SSO.ApiServices
{
    public class AspNetUserRolesService : IAspNetUserRolesService
    {
        private readonly IApiUrlConfiguration _apiUrl;
        public AspNetUserRolesService(IApiUrlConfiguration apiUrl)
        {
            _apiUrl = apiUrl;
        }
        public async Task<AspNetUserRolesPagingResponse> getUserInRole(AspNetUserRolesPagingRequest request)
        {
            try
            {
                AspNetUserRolesPagingResponse result = new AspNetUserRolesPagingResponse();
                Response response = await RestfulApi<Response>.PostAsync("api/user-role/list-user-in-role", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<AspNetUserRolesPagingResponse>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUserRolesService Error: {ex.Message}");
                return new AspNetUserRolesPagingResponse();
                throw;
            }
        }
        public async Task<AspNetUserRolesPagingResponse> getUserNotInRole(AspNetUserRolesPagingRequest request)
        {
            try
            {
                AspNetUserRolesPagingResponse result = new AspNetUserRolesPagingResponse();
                Response response = await RestfulApi<Response>.PostAsync("api/user-role/list-user-not-in-role", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<AspNetUserRolesPagingResponse>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUserRolesService Error: {ex.Message}");
                return new AspNetUserRolesPagingResponse();
                throw;
            }
        }
        public async Task<int> inserts(AspNetUserRolesRequest request)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync("api/user-role/inserts", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUserRolesService Error: {ex.Message}");
                return 0;
                throw;
            }
        }
        public async Task<int> deletes(AspNetUserRolesRequest request)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync("api/user-role/deletes", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetUserRolesService Error: {ex.Message}");
                return 0;
                throw;
            }
        }
    }
}
