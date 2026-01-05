using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Repositories.Contracts;
using Repositories.Interfaces;
using Repositories.SSOServices.Interfaces;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Repositories.SSOServices
{
    public class AspNetRolesServices : BaseService, IAspNetRolesServices
    {
        private readonly IRepository<AspNetRoles> _aspNetRolesRepository;
        public AspNetRolesServices(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
            _aspNetRolesRepository = _unitOfWork.GetRepository<AspNetRoles>();
        }

        public async Task<AspNetRolesPagingResponse> GetList(AspNetRolesPagingRequest request)
        {
            var data = _aspNetRolesRepository.GetQuery().Where(x => string.IsNullOrEmpty(request.Keywords) ||  x.Name.ToLower().Contains(request.Keywords)).AsQueryable();
            return new AspNetRolesPagingResponse()
            {
                //Data = _mapper.Map<List<AspNetRolesResponse>>(await data.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync()),
                Data = _mapper.Map<List<AspNetRolesResponse>>(await data.ToListAsync()),
                recordsTotal = await data.CountAsync()
            };
        }

        public async Task<AspNetRolesResponse> GetById(string id)
        {
            var res = await _aspNetRolesRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
            return _mapper.Map<AspNetRolesResponse>(res);
        }

        public async Task<int> Insert(AspNetRolesResponse request)
        {
            var role = _mapper.Map<AspNetRoles>(request);
            await _aspNetRolesRepository.AddEntityAsync(role);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> Update(AspNetRolesResponse request)
        {
            var res = await _aspNetRolesRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == request.Id);

            if(res == null)
                return 0;

            res.Name = request.Name;

            await _aspNetRolesRepository.UpdateEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> Delete(AspNetRoles request)
        {
            var res = await _aspNetRolesRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == request.Id);

            if (res == null)
                return 0;

            await _aspNetRolesRepository.DeleteEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();
        }
    }
}
