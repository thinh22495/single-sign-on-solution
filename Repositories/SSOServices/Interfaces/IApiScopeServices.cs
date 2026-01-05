using Models;
using IdentityServer4.EntityFramework.Entities;
using System.Threading.Tasks;
using Repositories.Contracts;

namespace Repositories.SSOServices.Interfaces
{
    public interface IApiScopeServices
    {
        /// <summary>
        /// Lấy danh sách
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<ApiScopePaging> GetAll(ApiScopeRequest requestModel);
        /// <summary>
        /// Lấy theo id
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<ApiScope> GetById(int id);
        /// <summary>
        /// Thêm mới
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> Create(ApiScope requestModel);
        /// <summary>
        /// Cập nhật
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> Update(ApiScope requestModel);
        /// <summary>
        /// Cập nhật trạng thái kích hoạt
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<int> UpdateActive(ApiScope requestModel);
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
        public Task<ApiScopePaging> GetNotInClient(ApiScopeRequest requestModel);
        /// <summary>
        /// get not in api resource
        /// </summary>
        /// <param name="requestModel"></param>
        /// <returns></returns>
        public Task<ApiScopePaging> GetNotInApiResource(ApiScopeRequest requestModel);
    }
}
