using Models;
using IdentityServer4.EntityFramework.Entities;
using System.Threading.Tasks;
using Repositories.Contracts;

namespace SSO.ApiServices
{
    public interface IApiResourceService
    {
        public Task<ApiResourcePaging> GetAll(ApiResourceRequest requestModel);
        public Task<ApiResource> GetById(int id);
        public Task<int> Create(ApiResource requestModel);
        public Task<int> Update(ApiResource requestModel);
        public Task<int> UpdateActive(ApiResource requestModel);
        public Task<int> Delete(int id);
        public Task<ApiResourcePaging> GetApiScopeByApiResource(ApiResourceRequest requestModel);
        public Task<int> CreateScope(ApiResourceRequest requestModel);
        public Task<int> DeleteScope(ApiResourceRequest requestModel);
    }
}
