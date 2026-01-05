using IdentityServer4.EntityFramework.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Models;
using Repositories.Interfaces;
using Repositories.SSOServices.Interfaces;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
//using IdentityServer4.Models;
using Client = IdentityServer4.EntityFramework.Entities.Client;
using Models.Entities;
using Repositories.Contracts;
//using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace Repositories.SSOServices
{
    public class ClientServices : BaseService, IClientServices
    {
        private readonly IRepository<Client> _clientRepository;
        private readonly IRepository<ClientPostLogoutRedirectUri> _clientPostLogoutRedirectUriRepository;
        private readonly IRepository<ClientRedirectUri> _clientRedirectUriRepository;
        private readonly IRepository<ClientScope> _clientScopeRepository;
        private readonly IRepository<ClientSecret> _clientSecretsRepository;
        private readonly IRepository<ClientGrantType> _clientGrantTypesRepository;
        public ClientServices(IUnitOfWork _unitOfWork, IMapper _mapper) : base(_unitOfWork, _mapper)
        {
            _clientRepository = _unitOfWork.GetRepository<Client>();
            _clientPostLogoutRedirectUriRepository = _unitOfWork.GetRepository<ClientPostLogoutRedirectUri>();
            _clientRedirectUriRepository = _unitOfWork.GetRepository<ClientRedirectUri>();
            _clientScopeRepository = _unitOfWork.GetRepository<ClientScope>();
            _clientSecretsRepository = _unitOfWork.GetRepository<ClientSecret>();
            _clientGrantTypesRepository = _unitOfWork.GetRepository<ClientGrantType>();
        }

        public async Task<int> Create(AppClient requestModel)
        {
            Client obj = new Client();
            obj.ClientId = requestModel.ClientId;
            obj.ClientName = requestModel.ClientName;
            obj.Description = requestModel.Description;
            obj.ClientUri = requestModel.ClientUri;

            await _clientRepository.AddEntityAsync(obj);
            await _unitOfWork.SaveChangesAsync();

            // insert grant type
            await CreateClientGrantType(new ClientRequest { ClientId = obj.Id, StrGrantTypes = requestModel.GrantTypes });

            // insert redirect uri
            await CreateRedirectUrl(new ClientRedirectUri { ClientId = obj.Id, RedirectUri = requestModel.RedirectUri });

            // insert logout uri
            await CreateLogoutUrl(new ClientPostLogoutRedirectUri { ClientId = obj.Id, PostLogoutRedirectUri = requestModel.LogoutUri });

            // insert secret
            if (!string.IsNullOrEmpty(requestModel.ClientSecret))
            {
                await CreateClientSecret(new ClientSecret { ClientId = obj.Id, Value = requestModel.ClientSecret, Description = "", Type = "SharedSecret" });

            }

            // insert scope
            await CreateScope(new ClientRequest { ClientId = obj.Id, StrScopes = requestModel.Scopes });

            return 1;
        }

        public async Task<int> CreateLogoutUrl(ClientPostLogoutRedirectUri requestModel)
        {
            ClientPostLogoutRedirectUri obj = new ClientPostLogoutRedirectUri();
            obj.ClientId = requestModel.ClientId;
            obj.PostLogoutRedirectUri = requestModel.PostLogoutRedirectUri;

            await _clientPostLogoutRedirectUriRepository.AddEntityAsync(obj);
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<int> CreateRedirectUrl(ClientRedirectUri requestModel)
        {
            ClientRedirectUri obj = new ClientRedirectUri();
            obj.ClientId = requestModel.ClientId;
            obj.RedirectUri = requestModel.RedirectUri;

            await _clientRedirectUriRepository.AddEntityAsync(obj);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> Delete(int id)
        {
            var res = await _clientRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
            if (res != null)
            {
                await _clientRepository.DeleteEntityAsync(res);
                return await _unitOfWork.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
        }

        public async Task<int> DeleteLogoutUrl(int id)
        {
            var res = await _clientPostLogoutRedirectUriRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
            if (res != null)
            {
                await _clientPostLogoutRedirectUriRepository.DeleteEntityAsync(res);
                return await _unitOfWork.SaveChangesAsync();
            }
            else
            {
                return 0;
            }

        }

        public async Task<int> DeleteRedirectUrl(int id)
        {
            var res = await _clientRedirectUriRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
            if (res != null)
            {
                await _clientRedirectUriRepository.DeleteEntityAsync(res);
                return await _unitOfWork.SaveChangesAsync();
            }
            else
            {
                return 0;
            }

        }

        public async Task<int> DeleteScope(ClientRequest requestModel)
        {
            string[] liID = requestModel.StrListIds.Split(',');
            foreach (string ID in liID)
            {
                var res = await _clientScopeRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == int.Parse(ID));
                if (res != null)
                {
                    await _clientScopeRepository.DeleteEntityAsync(res);
                }
            }
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ClientPaging> GetAll(ClientRequest requestModel)
        {
            var data = _clientRepository.GetQuery().Where(x => string.IsNullOrEmpty(requestModel.Keywords) || x.ClientId.ToLower().Contains(requestModel.Keywords)).AsQueryable();
            return new ClientPaging()
            {
                //Data = _mapper.Map<List<ClientPaging>>(await data.Skip((requestModel.Page - 1) * requestModel.PageSize).Take(requestModel.PageSize).ToListAsync()),
                ListClient = _mapper.Map<List<Client>>(await data.ToListAsync()),
                recordsTotal = await data.CountAsync()
            };
        }

        public async Task<Client> GetById(int id)
        {
            Client res = await _clientRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
            return res;
        }

        public async Task<List<ClientPostLogoutRedirectUri>> GetLogoutUrisByClient(int clientId)
        {
            var res = _clientPostLogoutRedirectUriRepository.GetQuery().Where(x => x.ClientId == clientId).AsQueryable();
            return res.ToList();
        }

        public async Task<List<ClientRedirectUri>> GetRedirectUrisByClient(int clientId)
        {
            var res = _clientRedirectUriRepository.GetQuery().Where(x => x.ClientId == clientId).AsQueryable();
            return res.ToList();
        }
        public async Task<ClientPaging> GetIdentityResourceByClient(ClientRequest requestModel)
        {
            var res = _clientScopeRepository.GetQuery().Where(x => x.ClientId == requestModel.ClientId);
            return new ClientPaging()
            {
                ListScope = res.ToList()
            };
            //p_ClientScopes_GetIdentityResourceByClient  
        }

        public async Task<int> Update(Client requestModel)
        {
            var res = await _clientRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);
            if (res == null)
                return 0;

            res.Enabled = requestModel.Enabled;
            res.ClientName = requestModel.ClientName;
            res.ClientUri = requestModel.ClientUri;
            res.Description = requestModel.Description;
            res.RequireConsent = requestModel.RequireConsent;
            res.AllowRememberConsent = requestModel.AllowRememberConsent;

            await _clientRepository.UpdateEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> UpdateActive(Client requestModel)
        {
            var res = await _clientRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);
            if (res == null)
                return 0;

            res.Enabled = requestModel.Enabled;

            await _clientRepository.UpdateEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<int> UpdateLogoutUrl(ClientPostLogoutRedirectUri requestModel)
        {
            var res = await _clientPostLogoutRedirectUriRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);
            if (res == null)
                return 0;

            res.PostLogoutRedirectUri = requestModel.PostLogoutRedirectUri;

            await _clientPostLogoutRedirectUriRepository.UpdateEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<int> UpdateRedirectUrl(ClientRedirectUri requestModel)
        {
            var res = await _clientRedirectUriRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);
            if (res == null)
                return 0;

            res.RedirectUri = requestModel.RedirectUri;

            await _clientRedirectUriRepository.UpdateEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<int> CreateScope(ClientRequest requestModel)
        {
            string[] liScopes = requestModel.StrScopes.Split(',');
            foreach (string Scope in liScopes)
            {
                var obj = new ClientScope();
                obj.ClientId = requestModel.ClientId;
                obj.Scope = Scope;

                var res = await _clientScopeRepository.GetQuery().FirstOrDefaultAsync(x => x.ClientId == obj.ClientId && x.Scope == obj.Scope);
                if (res == null)
                    await _clientScopeRepository.AddEntityAsync(obj);
            }
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ClientPaging> GetApiScopeByClient(ClientRequest requestModel)
        {
            var res = _clientScopeRepository.GetQuery().Where(x => x.ClientId == requestModel.ClientId && (string.IsNullOrEmpty(requestModel.Keywords) || x.Scope.Contains(requestModel.Keywords)));
            return new ClientPaging()
            {
                ListScope = res.ToList()
            };
        }

        public async Task<List<ClientSecret>> GetSecretByClient(int clientId)
        {
            var res = _clientSecretsRepository.GetQuery().Where(x => x.ClientId == clientId);
            return res.ToList();

        }

        public async Task<int> CreateClientSecret(ClientSecret requestModel)
        {
            var obj = new ClientSecret();
            obj.ClientId = requestModel.ClientId;
            obj.Value = requestModel.Value;
            obj.Description = requestModel.Description;
            obj.Type = "SharedSecret";

            //var res = await _clientSecretsRepository.GetQuery().FirstOrDefaultAsync(x => x.ClientId == obj.ClientId);

            //if (res == null)
            //    return 0;

            await _clientSecretsRepository.AddEntityAsync(obj);
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<int> UpdateClientSecret(ClientSecret requestModel)
        {
            var res = await _clientSecretsRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);

            if (res == null)
            {
                return 0;
            }
            else
            {
                res.Value = requestModel.Value;
                res.Description = requestModel.Description;

                await _clientSecretsRepository.UpdateEntityAsync(res);
                return await _unitOfWork.SaveChangesAsync();
            }

        }

        public async Task<int> DeleteClientSecret(ClientRequest requestModel)
        {
            string[] liID = requestModel.StrListIds.Split(',');
            foreach (string ID in liID)
            {
                var res = await _clientSecretsRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == int.Parse(ID));

                if (res != null)
                {
                    await _clientSecretsRepository.DeleteEntityAsync(res);
                }
            }
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<List<ClientGrantType>> GetGrantTypeByClient(int clientId)
        {
            var res = await _clientGrantTypesRepository.GetQuery().Where(x => x.ClientId == clientId).ToListAsync();
            return res;

        }

        public async Task<int> CreateClientGrantType(ClientRequest requestModel)
        {
            string[] liGrantType = requestModel.StrGrantTypes.Split(",");
            foreach (string GrantType in liGrantType)
            {
                ClientGrantType obj = await _clientGrantTypesRepository.GetQuery().Where(x => x.ClientId == requestModel.ClientId && x.GrantType == GrantType).FirstOrDefaultAsync();
                if (obj == null)
                {
                    ClientGrantType _obj = new ClientGrantType();
                    _obj.ClientId = requestModel.ClientId;
                    _obj.GrantType = GrantType;

                    await _clientGrantTypesRepository.AddEntityAsync(_obj);
                }
            }
            await _unitOfWork.SaveChangesAsync();
            return 1;
        }

        public async Task<int> UpdateTokenSettings(Client requestModel)
        {
            var obj = _clientRepository.GetQuery().FirstOrDefault(x => x.Id == requestModel.Id);
            if (obj == null)
            {
                return 0;
            }
            else
            {
                obj.IdentityTokenLifetime = requestModel.IdentityTokenLifetime;
                obj.AccessTokenLifetime = requestModel.AccessTokenLifetime;
                obj.AuthorizationCodeLifetime = requestModel.AuthorizationCodeLifetime;
                obj.ConsentLifetime = requestModel.ConsentLifetime;
                obj.UserSsoLifetime = requestModel.UserSsoLifetime;
                obj.FrontChannelLogoutUri = requestModel.FrontChannelLogoutUri;
                obj.PairWiseSubjectSalt = requestModel.PairWiseSubjectSalt;

                await _clientRepository.UpdateEntityAsync(obj);
                return await _unitOfWork.SaveChangesAsync();
            }

        }
    }
}
