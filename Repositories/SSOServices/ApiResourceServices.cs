using IdentityServer4.EntityFramework.Entities;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Repositories.SSOServices.Interfaces;
using Repositories.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Repositories.Contracts;

namespace Repositories.SSOServices
{
    public class ApiResourceServices : BaseService, IApiResourceServices
    {
        private readonly IRepository<ApiResource> _apiResourceRepository;
        private readonly IRepository<ApiResourceScope> _apiResourceScopeRepository;
        public ApiResourceServices(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
            _apiResourceRepository = _unitOfWork.GetRepository<ApiResource>();
            _apiResourceScopeRepository = _unitOfWork.GetRepository<ApiResourceScope>();
        }

        public async Task<int> Create(ApiResource requestModel)
        {
            await _apiResourceRepository.AddEntityAsync(requestModel);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> Delete(int id)
        {
            var res = await _apiResourceRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);

            if (res == null)
                return 0;

            await _apiResourceRepository.DeleteEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ApiResourcePaging> GetAll(ApiResourceRequest request)
        {
            var data = _apiResourceRepository.GetQuery().Where(x => string.IsNullOrEmpty(request.Keywords) || (x.Name.ToLower().Contains(request.Keywords) || x.DisplayName.ToLower().Contains(request.Keywords))).AsQueryable();
            return new ApiResourcePaging()
            {
                //ListApiResource = _mapper.Map<List<ApiResource>>(await data.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync()),
                ListApiResource = _mapper.Map<List<ApiResource>>(await data.ToListAsync()),
                Total = await data.CountAsync()
            };
        }

        public async Task<ApiResource> GetById(int id)
        {
            var res = await _apiResourceRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
            return _mapper.Map<ApiResource>(res);
        }

        public async Task<int> Update(ApiResource requestModel)
        {
            var res = await _apiResourceRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);

            if (res == null)
                return 0;

            res.Enabled = requestModel.Enabled;
            res.Name = requestModel.Name;
            res.DisplayName = requestModel.DisplayName;
            res.Description = requestModel.Description;
            res.AllowedAccessTokenSigningAlgorithms = requestModel.AllowedAccessTokenSigningAlgorithms;
            res.ShowInDiscoveryDocument = requestModel.ShowInDiscoveryDocument;
            res.NonEditable = requestModel.NonEditable;

            await _apiResourceRepository.UpdateEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<int> UpdateActive(ApiResource requestModel)
        {
            var res = await _apiResourceRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);

            if (res == null)
                return 0;

            res.Enabled = requestModel.Enabled;

            await _apiResourceRepository.UpdateEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<ApiResourcePaging> GetApiScopeByApiResource(ApiResourceRequest requestModel)
        {
            var data = _apiResourceScopeRepository.GetQuery().Where(x => (string.IsNullOrEmpty(requestModel.Keywords) ||( x.Scope.ToLower().Contains(requestModel.Keywords))) && x.ApiResourceId == requestModel.ApiResourceId).AsQueryable();
            return new ApiResourcePaging()
            {
                ListApiScope = _mapper.Map<List<ApiResourceScope>>(await data.ToListAsync())
            };
        }

        public async Task<int> CreateScope(ApiResourceRequest requestModel)
        {
            if ( string.IsNullOrEmpty(requestModel.StrScopes)) return 0;
            string[] liScope = requestModel.StrScopes.Split(',');
            foreach (string s in liScope)
            {
                ApiResourceScope obj = new  ApiResourceScope(); 
                obj.ApiResourceId = requestModel.ApiResourceId;
                obj.Scope = s;
                await _apiResourceScopeRepository.AddEntityAsync(obj);
            }    
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<int> DeleteScope(ApiResourceRequest requestModel)
        {
            var res = await _apiResourceScopeRepository.GetQuery().FirstOrDefaultAsync(x => x.ApiResourceId == requestModel.ApiResourceId);

            if (res == null)
                return 0;

            await _apiResourceScopeRepository.DeleteEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();
        }
    }
}
