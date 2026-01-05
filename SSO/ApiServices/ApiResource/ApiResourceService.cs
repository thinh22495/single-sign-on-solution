using IdentityServer4.EntityFramework.Entities;
using Newtonsoft.Json;
using Repositories.Contracts;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Utilities;

namespace SSO.ApiServices
{
    public class ApiResourceService : IApiResourceService
    {
        private readonly IApiUrlConfiguration _apiUrl;
        public ApiResourceService(IApiUrlConfiguration apiUrl)
        {
            _apiUrl = apiUrl;
        }

        public async Task<int> Create(ApiResource requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/api-resource/create", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiResourceService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> CreateScope(ApiResourceRequest requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/api-resource/create-scope", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiResourceService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/api-resource/delete", id, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiResourceService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> DeleteScope(ApiResourceRequest requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/api-resource/delete-scope", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiResourceService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<ApiResourcePaging> GetAll(ApiResourceRequest requestModel)
        {
            try
            {
                ApiResourcePaging result = new ApiResourcePaging();
                Response response = await RestfulApi<Response>.PostAsync("api/api-resource/list", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<ApiResourcePaging>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiResourceService error: {ex.Message}");
                return new ApiResourcePaging();
            }
        }

        public async Task<ApiResourcePaging> GetApiScopeByApiResource(ApiResourceRequest requestModel)
        {
            try
            {
                ApiResourcePaging result = new();
                Response response = await RestfulApi<Response>.PostAsync("api/api-resource/list-api-scope-by-resource", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<ApiResourcePaging>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiResourceService error: {ex.Message}");
                return new ApiResourcePaging();
            }
        }

        public async Task<ApiResource> GetById(int id)
        {
            try
            {
                ApiResource result = null;
                Response response = await RestfulApi<Response>.GetAsync($"api/api-resource/{id}", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<ApiResource>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiResourceService error: {ex.Message}");
                return null;
            }
        }

        public async Task<int> Update(ApiResource requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/api-resource/update", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiResourceService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> UpdateActive(ApiResource requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/api-resource/update-active", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ApiResourceService error: {ex.Message}");
                return 0;
            }
        }
    }
}
