using Utilities;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Models.Entities;
using Repositories.Contracts;

namespace SSO.ApiServices
{
    public class AspNetRolesService : IAspNetRolesService
    {
        private readonly IApiUrlConfiguration _apiUrl;
        public AspNetRolesService(IApiUrlConfiguration apiUrl)
        {
            _apiUrl = apiUrl;
        }
        public async Task<AspNetRolesPagingResponse> GetList(AspNetRolesPagingRequest request)
        {
            try
            {
                AspNetRolesPagingResponse result = new AspNetRolesPagingResponse();
                Response response = await RestfulApi<Response>.PostAsync("api/role/list", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<AspNetRolesPagingResponse>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetRolesService error: {ex.Message}");
                return new AspNetRolesPagingResponse();
            }
        }

        public async Task<AspNetRolesResponse> GetById(string id)
        {
            try
            {
                AspNetRolesResponse result = new AspNetRolesResponse();
                if (string.IsNullOrEmpty(id)) return result;
                Response response = await RestfulApi<Response>.GetAsync($"api/role/detail?id={id}", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<AspNetRolesResponse>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetRolesService error: {ex.Message}");
                return null;
            }
        }
        public async Task<int> Insert(AspNetRolesResponse request)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/role/insert", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetRolesService error: {ex.Message}");
                return 0;
            }
        }
        public async Task<int> Update(AspNetRolesResponse request)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/role/update", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetRolesService error: {ex.Message}");
                return 0;
                throw;
            }
        }
        public async Task<int> Delete(AspNetRoles request)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/role/delete", request, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"AspNetRolesService error: {ex.Message}");
                return 0;
                throw;
            }
        }
    }
}
