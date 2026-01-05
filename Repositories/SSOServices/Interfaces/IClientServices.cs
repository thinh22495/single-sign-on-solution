using Models;
using IdentityServer4.EntityFramework.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using Models.Entities;
using Repositories.Contracts;

namespace Repositories.SSOServices.Interfaces
{
    public interface IClientServices
    {
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<ClientPaging> GetAll(ClientRequest requestModel);
        /// <summary>
        /// Lấy theo id
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<Client> GetById(int id);
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> Create(AppClient requestModel);
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> Update(Client requestModel);
        /// <summary>
        /// Cập nhật trạng thái kích hoạt
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> UpdateActive(Client requestModel);
        /// <summary>
        /// Xoá
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<int> Delete(int id);
        /// <summary>
        /// get redirect uri by client
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public Task<List<ClientRedirectUri>> GetRedirectUrisByClient(int clientId);
        /// <summary>
        /// get logout uri by client
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public Task<List<ClientPostLogoutRedirectUri>> GetLogoutUrisByClient(int clientId);
        /// <summary>
        /// Add redirect url
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> CreateRedirectUrl(ClientRedirectUri requestModel);
        /// <summary>
        /// Update redirect url
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> UpdateRedirectUrl(ClientRedirectUri requestModel);
        /// <summary>
        /// Delete redirect url
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<int> DeleteRedirectUrl(int id);
        /// <summary>
        /// Add logout url
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> CreateLogoutUrl(ClientPostLogoutRedirectUri requestModel);
        /// <summary>
        /// Update logout url
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> UpdateLogoutUrl(ClientPostLogoutRedirectUri requestModel);
        /// <summary>
        /// Delete logout url
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<int> DeleteLogoutUrl(int id);
        /// <summary>
        /// get identity resource by client
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<ClientPaging> GetIdentityResourceByClient(ClientRequest requestModel);
        /// <summary>
        /// create scope
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> CreateScope(ClientRequest requestModel);
        /// <summary>
        /// delete scope
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> DeleteScope(ClientRequest requestModel);
        /// <summary>
        /// get api scope by client
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<ClientPaging> GetApiScopeByClient(ClientRequest requestModel);
        /// <summary>
        /// get secret by client
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public Task<List<ClientSecret>> GetSecretByClient(int clientId);
        /// <summary>
        /// Add client secret
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> CreateClientSecret(ClientSecret requestModel);
        /// <summary>
        /// Update client secret
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> UpdateClientSecret(ClientSecret requestModel);
        /// <summary>
        /// Delete client secret
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> DeleteClientSecret(ClientRequest requestModel);
        /// <summary>
        /// get grant types by client
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public Task<List<ClientGrantType>> GetGrantTypeByClient(int clientId);
        /// <summary>
        /// Add client grant type
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> CreateClientGrantType(ClientRequest requestModel);
        /// <summary>
        /// Update token settings
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> UpdateTokenSettings(Client requestModel);
    }
}
