using IdentityServer4.EntityFramework.Entities;
using System.Threading.Tasks;
using System.Collections.Generic;
using Repositories.Contracts;

namespace Repositories.SSOServices.Interfaces
{
    public interface IIdentityResourceServices
    {
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<IdentityResourcePaging> GetAllAsync(IdentityResourceRequest requestModel);
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<IdentityResource> GetAll();
        /// <summary>
        /// Lấy theo id
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<IdentityResource> GetById(int id);
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> CreateAsync(IdentityResource requestModel);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public int Create(IdentityResource requestModel);
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> Update(IdentityResource requestModel);
        /// <summary>
        /// Cập nhật trạng thái kích hoạt
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> UpdateActive(IdentityResource requestModel);
        /// <summary>
        /// Xoá
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<int> Delete(int id);
        /// <summary>
        /// get not in client
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<IdentityResourcePaging> GetNotInClient(IdentityResourceRequest requestModel);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int CheckExist();
    }
}
