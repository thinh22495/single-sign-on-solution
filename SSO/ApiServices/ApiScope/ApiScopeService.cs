using Models;
using Utilities;
using IdentityServer4.EntityFramework.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Repositories.Contracts;

namespace SSO.ApiServices
{
    public class ApiScopeService : IApiScopeService
    {
        private readonly IApiUrlConfiguration _apiUrl;
        public ApiScopeService(IApiUrlConfiguration apiUrl)
        {
            _apiUrl = apiUrl;
        }

        public async Task<int> Create(ApiScope requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/api-scope/create", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiScopeService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/api-scope/delete", id, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiScopeService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<ApiScopePaging> GetAll(ApiScopeRequest requestModel)
        {
            try
            {
                ApiScopePaging result = new ApiScopePaging();
                Response response = await RestfulApi<Response>.PostAsync("api/api-scope/list", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<ApiScopePaging>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiScopeService error: {ex.Message}");
                return new ApiScopePaging();
            }
        }

        public async Task<ApiScope> GetById(int id)
        {
            try
            {
                ApiScope result = null;
                Response response = await RestfulApi<Response>.GetAsync($"api/api-scope/{id}", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<ApiScope>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiScopeService error: {ex.Message}");
                return null;
            }
        }

        public async Task<ApiScopePaging> GetNotInApiResource(ApiScopeRequest requestModel)
        {
            try
            {
                ApiScopePaging result = new();
                Response response = await RestfulApi<Response>.PostAsync("api/api-scope/list-not-in-api-resource", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<ApiScopePaging>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiScopeService error: {ex.Message}");
                return new ApiScopePaging();
            }
        }

        public async Task<ApiScopePaging> GetNotInClient(ApiScopeRequest requestModel)
        {
            try
            {
                ApiScopePaging result = new();
                Response response = await RestfulApi<Response>.PostAsync("api/api-scope/list-not-in-client", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<ApiScopePaging>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiScopeService error: {ex.Message}");
                return new ApiScopePaging();
            }
        }

        public async Task<int> Update(ApiScope requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/api-scope/update", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiScopeService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> UpdateActive(ApiScope requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/api-scope/update-active", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiScopeService error: {ex.Message}");
                return 0;
            }
        }
    }
}
