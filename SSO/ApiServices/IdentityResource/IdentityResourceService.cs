using Utilities;
using IdentityServer4.EntityFramework.Entities;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Repositories.Contracts;

namespace SSO.ApiServices
{
    public class IdentityResourceService : IIdentityResourceService
    {
        private readonly IApiUrlConfiguration _apiUrl;
        public IdentityResourceService(IApiUrlConfiguration apiUrl)
        {
            _apiUrl = apiUrl;
        }

        public async Task<int> Create(IdentityResource requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/identity-resource/create", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"IdentityResourceService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/identity-resource/delete", id, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"IdentityResourceService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<IdentityResourcePaging> GetAll(IdentityResourceRequest requestModel)
        {
            try
            {
                IdentityResourcePaging result = new IdentityResourcePaging();
                Response response = await RestfulApi<Response>.PostAsync("api/identity-resource/list", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<IdentityResourcePaging>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"IdentityResourceService error: {ex.Message}");
                return new IdentityResourcePaging();
            }
        }

        public async Task<IdentityResource> GetById(int id)
        {
            try
            {
                IdentityResource result = null;
                Response response = await RestfulApi<Response>.GetAsync($"api/identity-resource/{id}", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<IdentityResource>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"IdentityResourceService error: {ex.Message}");
                return null;
            }
        }

        public async Task<IdentityResourcePaging> GetNotInClient(IdentityResourceRequest requestModel)
        {
            try
            {
                IdentityResourcePaging result = new IdentityResourcePaging();
                Response response = await RestfulApi<Response>.PostAsync("api/identity-resource/list-not-in-client", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<IdentityResourcePaging>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"IdentityResourceService error: {ex.Message}");
                return new IdentityResourcePaging();
            }
        }

        public async Task<int> Update(IdentityResource requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/identity-resource/update", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"IdentityResourceService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> UpdateActive(IdentityResource requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/identity-resource/update-active", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"IdentityResourceService error: {ex.Message}");
                return 0;
            }
        }
    }
}
