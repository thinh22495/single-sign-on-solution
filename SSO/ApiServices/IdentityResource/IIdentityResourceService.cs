using Models;
using IdentityServer4.EntityFramework.Entities;
using System.Threading.Tasks;
using Repositories.Contracts;

namespace SSO.ApiServices
{
    public interface IIdentityResourceService
    {
        public Task<IdentityResourcePaging> GetAll(IdentityResourceRequest requestModel);
        public Task<IdentityResource> GetById(int id);
        public Task<int> Create(IdentityResource requestModel);
        public Task<int> Update(IdentityResource requestModel);
        public Task<int> UpdateActive(IdentityResource requestModel);
        public Task<int> Delete(int id);
        public Task<IdentityResourcePaging> GetNotInClient(IdentityResourceRequest requestModel);
    }
}
