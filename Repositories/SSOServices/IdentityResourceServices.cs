using IdentityServer4.EntityFramework.Entities;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Repositories.SSOServices.Interfaces;
using Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using AutoMapper;
using Repositories.Contracts;

namespace Repositories.SSOServices
{
    public class IdentityResourceServices : BaseService, IIdentityResourceServices
    {
        private readonly IRepository<IdentityResource> _identityResourceRepository;
        private readonly IRepository<ClientScope> _clientScopeRepository;
        public IdentityResourceServices(IUnitOfWork _unitOfWork, IMapper _mapper) : base(_unitOfWork, _mapper)
        {
            _identityResourceRepository = _unitOfWork.GetRepository<IdentityResource>();
            _clientScopeRepository = _unitOfWork.GetRepository<ClientScope>();
        }

        public async Task<int> CreateAsync(IdentityResource requestModel)
        {
            IdentityResource obj = new IdentityResource();
            obj.Name = requestModel.Name;
            obj.DisplayName = requestModel.DisplayName;
            obj.Description = requestModel.Description;

            await _identityResourceRepository.AddEntityAsync(obj);
            return await _unitOfWork.SaveChangesAsync();

        }

        public int Create(IdentityResource requestModel)
        {
            IdentityResource obj = new IdentityResource();
            obj.Name = requestModel.Name;
            obj.DisplayName = requestModel.DisplayName;
            obj.Description = requestModel.Description;
            obj.UserClaims = requestModel.UserClaims;

            _identityResourceRepository.AddEntity(obj);
            return  _unitOfWork.SaveChanges();
        }

        public async Task<int> Delete(int id)
        {
            IdentityResource obj = await _identityResourceRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                await _identityResourceRepository.DeleteEntityAsync(obj);
                return await _unitOfWork.SaveChangesAsync();
            }
            else { return 0; }
        }

        public async Task<IdentityResourcePaging> GetAllAsync(@IdentityResourceRequest requestModel)
        {
            //p_IdentityResources_GetAll

            var data = _identityResourceRepository.GetQuery().Where(x => string.IsNullOrEmpty(requestModel.Keywords) || x.Name.ToLower().Contains(requestModel.Keywords)).AsQueryable();
            return new IdentityResourcePaging()
            {
                //ListIdentityResource = _mapper.Map<List<IdentityResource>>(await data.Skip((requestModel.Page - 1) * requestModel.PageSize).Take(requestModel.PageSize).ToListAsync()),
                ListIdentityResource = _mapper.Map<List<IdentityResource>>(await data.ToListAsync()),
                Total = await data.CountAsync()
            };

        }

        public List<IdentityResource> GetAll()
        {
            var data = _identityResourceRepository.GetQuery().ToList();
            return data;
        }

        public int CheckExist()
        {
            return _identityResourceRepository.GetQuery().Count();
        }

        public async Task<IdentityResource> GetById(int id)
        {
            IdentityResource obj = await _identityResourceRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return null;
            }
        }

        public async Task<IdentityResourcePaging> GetNotInClient(IdentityResourceRequest requestModel)
        {
            var scopes = await _clientScopeRepository.GetQuery().Where(x => x.ClientId == requestModel.ClientId).Select(x => x.Scope).ToArrayAsync();

            var res = _identityResourceRepository.GetQuery().Where(ir => string.IsNullOrEmpty(requestModel.Keywords) || (ir.Name.Contains(requestModel.Keywords) || ir.DisplayName.Contains(requestModel.Keywords)))
                .Where(x => !scopes.Contains(x.Name));
            return new IdentityResourcePaging()
            {
                ListIdentityResource = _mapper.Map<List<IdentityResource>>(await res.ToArrayAsync()),
                Total = await res.CountAsync(),
            };

        }

        public async Task<int> Update(IdentityResource requestModel)
        {
            IdentityResource obj = await _identityResourceRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);
            if (obj != null)
            {
                obj.Enabled = requestModel.Enabled;
                obj.Name = requestModel.Name;
                obj.DisplayName = requestModel.DisplayName;
                obj.Description = requestModel.Description;
                obj.Required = requestModel.Required;
                obj.Emphasize = requestModel.Emphasize;
                obj.ShowInDiscoveryDocument = requestModel.ShowInDiscoveryDocument;
                obj.NonEditable = requestModel.NonEditable;

                await _identityResourceRepository.UpdateEntityAsync(obj);
                return await _unitOfWork.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
           
        }

        public async Task<int> UpdateActive(IdentityResource requestModel)
        {
            IdentityResource obj = await _identityResourceRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == requestModel.Id);
            if (obj != null)
            {
                obj.Enabled = requestModel.Enabled;
            
                await _identityResourceRepository.UpdateEntityAsync(obj);
                return await _unitOfWork.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
        }
    }
}
