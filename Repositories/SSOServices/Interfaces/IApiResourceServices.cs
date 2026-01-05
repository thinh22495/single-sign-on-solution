using Models;
using IdentityServer4.EntityFramework.Entities;
using System.Threading.Tasks;
using Repositories.Contracts;

namespace Repositories.SSOServices.Interfaces
{
    public interface IApiResourceServices
    {
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<ApiResourcePaging> GetAll(ApiResourceRequest requestModel);
        /// <summary>
        /// Lấy theo id
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<ApiResource> GetById(int id);
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> Create(ApiResource requestModel);
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> Update(ApiResource requestModel);
        /// <summary>
        /// Cập nhật trạng thái kích hoạt
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> UpdateActive(ApiResource requestModel);
        /// <summary>
        /// Xoá
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<int> Delete(int id);
        /// <summary>
        /// get identity resource by api resource
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<ApiResourcePaging> GetApiScopeByApiResource(ApiResourceRequest requestModel);
        /// <summary>
        /// create scope
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> CreateScope(ApiResourceRequest requestModel);
        /// <summary>
        /// delete scope
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> DeleteScope(ApiResourceRequest requestModel);
    }
}
