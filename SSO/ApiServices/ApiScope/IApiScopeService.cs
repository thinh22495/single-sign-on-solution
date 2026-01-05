using Models;
using IdentityServer4.EntityFramework.Entities;
using System.Threading.Tasks;
using Repositories.Contracts;

namespace SSO.ApiServices
{
    public interface IApiScopeService
    {
        public Task<ApiScopePaging> GetAll(ApiScopeRequest requestModel);
        public Task<ApiScope> GetById(int id);
        public Task<int> Create(ApiScope requestModel);
        public Task<int> Update(ApiScope requestModel);
        public Task<int> UpdateActive(ApiScope requestModel);
        public Task<int> Delete(int id);
        public Task<ApiScopePaging> GetNotInClient(ApiScopeRequest requestModel);
        public Task<ApiScopePaging> GetNotInApiResource(ApiScopeRequest requestModel);
    }
}
