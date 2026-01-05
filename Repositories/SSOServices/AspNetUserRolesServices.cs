using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Repositories.Contracts;
using Repositories.Interfaces;
using Repositories.SSOServices.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Repositories.SSOServices
{
    public class AspNetUserRolesServices : BaseService, IAspNetUserRolesServices
    {

        private readonly IRepository<AspNetUserRoles> _aspNetUserRolesRepository;
        private readonly IRepository<AspNetUsers> _aspNetUsersRepository;
        public AspNetUserRolesServices(IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _aspNetUserRolesRepository = _unitOfWork.GetRepository<AspNetUserRoles>();
            _aspNetUsersRepository = _unitOfWork.GetRepository<AspNetUsers>();
        }

        public async Task<AspNetUserRolesPagingResponse> GetUserInRole(AspNetUserRolesPagingRequest request)
        {

            var userIds = await _aspNetUserRolesRepository.GetQuery()
                                .Where(x => x.RoleId == request.RoleId)
                                .Select(x => x.UserId).ToArrayAsync();

            var data = _aspNetUsersRepository.GetQuery().Where(x => userIds.Contains(x.Id));


            return new AspNetUserRolesPagingResponse()
            {
                //Data = _mapper.Map<List<AspNetUserRolesResponse>>(await data.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync()),
                Data = _mapper.Map<List<AspNetUserRolesResponse>>(await data.ToListAsync()),
                recordsTotal = await data.CountAsync()
            };
        }

        public async Task<AspNetUserRolesPagingResponse> GetUserNotInRole(AspNetUserRolesPagingRequest request)
        {
            var userIds = await _aspNetUserRolesRepository.GetQuery()
                                .Where(x => x.RoleId == request.RoleId)
                                .Select(x => x.UserId).ToArrayAsync();

            var data = _aspNetUsersRepository.GetQuery().Where(x => !userIds.Contains(x.Id));


            return new AspNetUserRolesPagingResponse()
            {
                //Data = _mapper.Map<List<AspNetUserRolesResponse>>(await data.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync()),
                Data = _mapper.Map<List<AspNetUserRolesResponse>>(await data.ToListAsync()),
                recordsTotal = await data.CountAsync()
            };
        }

        public async Task<int> Inserts(AspNetUserRolesRequest request)
        {
            string[] userIds = request.UserIds.Split(",");
            foreach (var item in userIds)
            {
                var obj = new AspNetUserRoles()
                {
                    RoleId = request.RoleId,
                    UserId = item,
                };
                await _aspNetUserRolesRepository.AddEntityAsync(obj);
            }

            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> Deletes(AspNetUserRolesRequest request)
        {
            string[] userIds = request.UserIds.Split(",");
            var res = await _aspNetUserRolesRepository.GetQuery()
                            .Where(x => x.RoleId == request.RoleId)
                            .Where(x => !userIds.Contains(x.UserId))
                            .ToArrayAsync();

            if (res == null)
                return 0;

            foreach (var item in res)
            {
                await _aspNetUserRolesRepository.DeleteEntityAsync(item);
            }

            return await _unitOfWork.SaveChangesAsync();

        }
    }
}
