using Dapper;
using Models;
using IdentityServer4.EntityFramework.Entities;
using System;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Models.Data;
using Repositories.SSOServices.Interfaces;
using Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using AutoMapper.Configuration.Conventions;
using AutoMapper;
using Repositories.Contracts;

namespace Repositories.SSOServices
{
    public class ApiScopeServices : BaseService, IApiScopeServices
    {
        private readonly IRepository<ApiScope> _apiScopeRepository;
        private readonly IRepository<ApiResourceScope> _apiResourceScopeRepository;
        private readonly IRepository<ClientScope> _clientScopeRepository;
        public ApiScopeServices(IUnitOfWork _unitOfWork, IMapper _mapper) : base(_unitOfWork, _mapper)
        {
            _apiScopeRepository = _unitOfWork.GetRepository<ApiScope>();
            _apiResourceScopeRepository = _unitOfWork.GetRepository<ApiResourceScope>();
            _clientScopeRepository = _unitOfWork.GetRepository<ClientScope>();
        }

        public async Task<int> Create(ApiScope requestModel)
        {
            await _apiScopeRepository.AddEntityAsync(requestModel);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> Delete(int id)
        {
            var res = await _apiScopeRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);

            if (res == null)
                return 0;

            await _apiScopeRepository.DeleteEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ApiScopePaging> GetAll(ApiScopeRequest request)
        {
            var data = _apiScopeRepository.GetQuery().Where(x => string.IsNullOrEmpty(request.Keywords) || ( x.Name.ToLower().Contains(request.Keywords) || x.DisplayName.ToLower().Contains(request.Keywords))).AsQueryable();
            return new ApiScopePaging()
            {
                //ListApiScope = _mapper.Map<List<ApiScope>>(await data.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync()),
                ListApiScope = _mapper.Map<List<ApiScope>>(await data.ToListAsync()),
                Total = await data.CountAsync()
            };
        }

        public async Task<ApiScope> GetById(int id)
        {
            return await _apiScopeRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ApiScopePaging> GetNotInClient(ApiScopeRequest request)
        {
            var dataClientScrope = await _clientScopeRepository.GetQuery()
                                       .Where(x => x.ClientId == request.ClientId)
                                       .Select(x => x.Scope)
                                       .ToListAsync();

            var data = await _apiScopeRepository.GetQuery()
                                        .Where(x => string.IsNullOrEmpty(request.Keywords) || (x.Name.ToLower().Contains(request.Keywords) || x.DisplayName.ToLower().Contains(request.Keywords)))
                                        .Where(x => dataClientScrope.IndexOf(x.Name) == -1) // Not in
                                        .ToArrayAsync();

            return new ApiScopePaging()
            {
                ListApiScope = _mapper.Map<List<ApiScope>>(data)
            };
        }

        public async Task<ApiScopePaging> GetNotInApiResource(ApiScopeRequest requestModel)
        {
            var dataResourceScrope = await _apiResourceScopeRepository.GetQuery()
                                      .Where(x => x.ApiResourceId == requestModel.ApiResourceId)
                                      .Select(x => x.Scope)
                                      .ToListAsync();

            var data = await _apiScopeRepository.GetQuery()
                                        .Where(x => string.IsNullOrEmpty(requestModel.Keywords) || (x.Name.ToLower().Contains(requestModel.Keywords) || x.DisplayName.ToLower().Contains(requestModel.Keywords)))
                                        .Where(x => dataResourceScrope.IndexOf(x.Name) == -1) // Not in
                                        .ToListAsync();

            return new ApiScopePaging()
            {
                ListApiScope = data
            };
        }

        public async Task<int> Update(ApiScope requestModel)
        {

            var res = await _apiScopeRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);

            if (res == null)
                return 0;

            res.Enabled = requestModel.Enabled;
            res.Name = requestModel.Name;
            res.DisplayName = requestModel.DisplayName;
            res.Description = requestModel.Description;
            res.Required = requestModel.Required;
            res.Emphasize = requestModel.Emphasize;
            res.ShowInDiscoveryDocument = requestModel.ShowInDiscoveryDocument;

            await _apiScopeRepository.UpdateEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<int> UpdateActive(ApiScope requestModel)
        {
            var res = await _apiScopeRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);

            if (res == null)
                return 0;

            res.Enabled = requestModel.Enabled;

            await _apiScopeRepository.UpdateEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();

        }
    }
}
