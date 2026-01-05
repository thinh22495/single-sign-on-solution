using Models;
using Utilities;
using IdentityServer4.EntityFramework.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Models.Entities;
using Repositories.Contracts;

namespace SSO.ApiServices
{
    public class ClientService : IClientService
    {
        private readonly IApiUrlConfiguration _apiUrl;
        public ClientService(IApiUrlConfiguration apiUrl)
        {
            _apiUrl = apiUrl;
        }

        public async Task<int> Create(AppClient requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/client/create", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> CreateLogoutUrl(ClientPostLogoutRedirectUri requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/client/create-logout-url", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> CreateRedirectUrl(ClientRedirectUri requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/client/create-redirect-url", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/client/delete", id, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> DeleteLogoutUrl(int id)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/client/delete-logout-url/{id}", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> DeleteRedirectUrl(int id)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/client/delete-redirect-url/{id}", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> DeleteScope(ClientRequest requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/client/delete-scope", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<ClientPaging> GetAll(ClientRequest requestModel)
        {
            try
            {
                ClientPaging result = new();
                Response response = await RestfulApi<Response>.PostAsync("api/client/list", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<ClientPaging>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return new ClientPaging();
            }
        }

        public async Task<Client> GetById(int id)
        {
            try
            {
                Client result = null;
                Response response = await RestfulApi<Response>.GetAsync($"api/client/{id}", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<Client>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return null;
            }
        }

        public async Task<List<ClientPostLogoutRedirectUri>> GetLogoutUrisByClient(int clientId)
        {
            try
            {
                List<ClientPostLogoutRedirectUri> result = new();
                Response response = await RestfulApi<Response>.GetAsync($"api/client/{clientId}/logout-uris", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<List<ClientPostLogoutRedirectUri>>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return new List<ClientPostLogoutRedirectUri>();
            }
        }

        public async Task<List<ClientRedirectUri>> GetRedirectUrisByClient(int clientId)
        {
            try
            {
                List<ClientRedirectUri> result = new();
                Response response = await RestfulApi<Response>.GetAsync($"api/client/{clientId}/redirect-uris", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<List<ClientRedirectUri>>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return new List<ClientRedirectUri>();
            }
        }

        public async Task<ClientPaging> GetIdentityResourceByClient(ClientRequest requestModel)
        {
            try
            {
                ClientPaging result = new();
                Response response = await RestfulApi<Response>.PostAsync("api/client/list-identity-resource-by-client", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<ClientPaging>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return new ClientPaging();
            }
        }

        public async Task<int> Update(Client requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/client/update", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> UpdateActive(Client requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/client/update-active", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> UpdateLogoutUrl(ClientPostLogoutRedirectUri requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/client/update-logout-url", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> UpdateRedirectUrl(ClientRedirectUri requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/client/update-redirect-url", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> CreateScope(ClientRequest requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/client/create-scope", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<ClientPaging> GetApiScopeByClient(ClientRequest requestModel)
        {
            try
            {
                ClientPaging result = new();
                Response response = await RestfulApi<Response>.PostAsync("api/client/list-api-scope-by-client", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<ClientPaging>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return new ClientPaging();
            }
        }

        public async Task<List<ClientSecret>> GetSecretByClient(int clientId)
        {
            try
            {
                List<ClientSecret> result = new();
                Response response = await RestfulApi<Response>.GetAsync($"api/client/{clientId}/client-secret", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<List<ClientSecret>>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return new List<ClientSecret>();
            }
        }

        public async Task<int> CreateClientSecret(ClientSecret requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/client/create-client-secret", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> UpdateClientSecret(ClientSecret requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/client/update-client-secret", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> DeleteClientSecret(ClientRequest requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.DeleteAsync($"api/client/delete-client-secret", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<List<ClientGrantType>> GetGrantTypeByClient(int clientId)
        {
            try
            {
                List<ClientGrantType> result = new();
                Response response = await RestfulApi<Response>.GetAsync($"api/client/{clientId}/client-grant-type", null, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<List<ClientGrantType>>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return new List<ClientGrantType>();
            }
        }

        public async Task<int> CreateClientGrantType(ClientRequest requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PostAsync($"api/client/create-client-grant-type", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> UpdateTokenSettings(Client requestModel)
        {
            try
            {
                int result = 0;
                Response response = await RestfulApi<Response>.PutAsync($"api/client/update-token-settings", requestModel, _apiUrl.GetApiUrlSSO());
                if (response.code == ResponseCode.SUCCESS)
                {
                    result = JsonConvert.DeserializeObject<int>(response.result.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ClientService error: {ex.Message}");
                return 0;
            }
        }
    }
}
