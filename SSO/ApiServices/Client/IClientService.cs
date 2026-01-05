using Models;
using IdentityServer4.EntityFramework.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Models.Entities;
using Repositories.Contracts;

namespace SSO.ApiServices
{
    public interface IClientService
    {
        public Task<ClientPaging> GetAll(ClientRequest requestModel);
        public Task<Client> GetById(int id);
        public Task<List<ClientRedirectUri>> GetRedirectUrisByClient(int clientId);
        public Task<List<ClientPostLogoutRedirectUri>> GetLogoutUrisByClient(int clientId);
        public Task<int> Create(AppClient requestModel);
        public Task<int> Update(Client requestModel);
        public Task<int> UpdateActive(Client requestModel);
        public Task<int> Delete(int id);
        public Task<int> CreateRedirectUrl(ClientRedirectUri requestModel);
        public Task<int> UpdateRedirectUrl(ClientRedirectUri requestModel);
        public Task<int> DeleteRedirectUrl(int id);
        public Task<int> CreateLogoutUrl(ClientPostLogoutRedirectUri requestModel);
        public Task<int> UpdateLogoutUrl(ClientPostLogoutRedirectUri requestModel);
        public Task<int> DeleteLogoutUrl(int id);
        public Task<ClientPaging> GetIdentityResourceByClient(ClientRequest requestModel);
        public Task<ClientPaging> GetApiScopeByClient(ClientRequest requestModel);
        public Task<int> CreateScope(ClientRequest requestModel);
        public Task<int> DeleteScope(ClientRequest requestModel);
        public Task<List<ClientSecret>> GetSecretByClient(int clientId);
        public Task<int> CreateClientSecret(ClientSecret requestModel);
        public Task<int> UpdateClientSecret(ClientSecret requestModel);
        public Task<int> DeleteClientSecret(ClientRequest requestModel);
        public Task<List<ClientGrantType>> GetGrantTypeByClient(int clientId);
        public Task<int> CreateClientGrantType(ClientRequest requestModel);
        public Task<int> UpdateTokenSettings(Client requestModel);
    }
}
