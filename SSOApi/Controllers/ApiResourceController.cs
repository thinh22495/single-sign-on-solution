using Models;
using IdentityServer4.EntityFramework.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Repositories.SSOServices.Interfaces;
using Repositories.Contracts;

namespace SSOApi.Controllers
{
    [Route("api/api-resource")]
    [ApiController]
    public class ApiResourceController : ControllerBase
    {
        private readonly IApiResourceServices _apiResourceRepository;

        public ApiResourceController(IApiResourceServices apiResourceRepository)
        {
            _apiResourceRepository = apiResourceRepository;
        }

        [Route("list")]
        [HttpPost]
        public async Task<object> GetAll(ApiResourceRequest requestModel)
        {
            Response res = new Response();
            try
            {
                ApiResourcePaging result = await _apiResourceRepository.GetAll(requestModel);
                res.code = ResponseCode.SUCCESS;
                res.message = ResponseDetail.SUCCESSDETAIL;
                res.result = result;
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.UNKNOWN_ERROR;
                res.message = ResponseDetail.UNKNOWN_ERRORDETAIL + " - " + ex.Message;
                res.result = null;
            }
            return res;
        }

        [Route("{id}")]
        [HttpGet]
        public async Task<object> GetById(int id)
        {
            Response res = new Response();
            try
            {
                ApiResource result = await _apiResourceRepository.GetById(id);
                res.code = result != null ? ResponseCode.SUCCESS : ResponseCode.DATA_NULL;
                res.message = result != null ? ResponseDetail.SUCCESSDETAIL : ResponseDetail.DATA_NULLDETAIL;
                res.result = result;
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.UNKNOWN_ERROR;
                res.message = ResponseDetail.UNKNOWN_ERRORDETAIL + " - " + ex.Message;
                res.result = null;
            }
            return res;
        }

        [Route("create")]
        [HttpPost]
        public async Task<object> Create(ApiResource requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _apiResourceRepository.Create(requestModel);
                res.code = result > 0 ? ResponseCode.SUCCESS : ResponseCode.DATA_NULL;
                res.message = result > 0 ? ResponseDetail.SUCCESSDETAIL : ResponseDetail.DATA_NULLDETAIL;
                res.result = result;
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.UNKNOWN_ERROR;
                res.message = ResponseDetail.UNKNOWN_ERRORDETAIL + " - " + ex.Message;
                res.result = null;
            }
            return res;
        }

        [Route("update")]
        [HttpPut]
        public async Task<object> Update(ApiResource requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _apiResourceRepository.Update(requestModel);
                res.code = result > 0 ? ResponseCode.SUCCESS : ResponseCode.DATA_NULL;
                res.message = result > 0 ? ResponseDetail.SUCCESSDETAIL : ResponseDetail.DATA_NULLDETAIL;
                res.result = result;
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.UNKNOWN_ERROR;
                res.message = ResponseDetail.UNKNOWN_ERRORDETAIL + " - " + ex.Message;
                res.result = null;
            }
            return res;
        }

        [Route("update-active")]
        [HttpPut]
        public async Task<object> UpdateActive(ApiResource requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _apiResourceRepository.UpdateActive(requestModel);
                res.code = result > 0 ? ResponseCode.SUCCESS : ResponseCode.DATA_NULL;
                res.message = result > 0 ? ResponseDetail.SUCCESSDETAIL : ResponseDetail.DATA_NULLDETAIL;
                res.result = result;
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.UNKNOWN_ERROR;
                res.message = ResponseDetail.UNKNOWN_ERRORDETAIL + " - " + ex.Message;
                res.result = null;
            }
            return res;
        }

        [Route("delete")]
        [HttpDelete]
        public async Task<object> Delete(int id)
        {
            Response res = new Response();
            try
            {
                int result = await _apiResourceRepository.Delete(id);
                res.code = result > 0 ? ResponseCode.SUCCESS : ResponseCode.DATA_NULL;
                res.message = result > 0 ? ResponseDetail.SUCCESSDETAIL : ResponseDetail.DATA_NULLDETAIL;
                res.result = result;
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.UNKNOWN_ERROR;
                res.message = ResponseDetail.UNKNOWN_ERRORDETAIL + " - " + ex.Message;
                res.result = null;
            }
            return res;
        }

        [Route("list-api-scope-by-resource")]
        [HttpPost]
        public async Task<object> GetApiScopeByApiResource(ApiResourceRequest requestModel)
        {
            Response res = new Response();
            try
            {
                ApiResourcePaging result = await _apiResourceRepository.GetApiScopeByApiResource(requestModel);
                res.code = ResponseCode.SUCCESS;
                res.message = ResponseDetail.SUCCESSDETAIL;
                res.result = result;
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.UNKNOWN_ERROR;
                res.message = ResponseDetail.UNKNOWN_ERRORDETAIL + " - " + ex.Message;
                res.result = null;
            }
            return res;
        }

        [Route("create-scope")]
        [HttpPost]
        public async Task<object> CreateScope(ApiResourceRequest requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _apiResourceRepository.CreateScope(requestModel);
                res.code = result > 0 ? ResponseCode.SUCCESS : ResponseCode.DATA_NULL;
                res.message = result > 0 ? ResponseDetail.SUCCESSDETAIL : ResponseDetail.DATA_NULLDETAIL;
                res.result = result;
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.UNKNOWN_ERROR;
                res.message = ResponseDetail.UNKNOWN_ERRORDETAIL + " - " + ex.Message;
                res.result = null;
            }
            return res;
        }

        [Route("delete-scope")]
        [HttpDelete]
        public async Task<object> DeleteScope(ApiResourceRequest requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _apiResourceRepository.DeleteScope(requestModel);
                res.code = result > 0 ? ResponseCode.SUCCESS : ResponseCode.DATA_NULL;
                res.message = result > 0 ? ResponseDetail.SUCCESSDETAIL : ResponseDetail.DATA_NULLDETAIL;
                res.result = result;
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.UNKNOWN_ERROR;
                res.message = ResponseDetail.UNKNOWN_ERRORDETAIL + " - " + ex.Message;
                res.result = null;
            }
            return res;
        }
    }
}
