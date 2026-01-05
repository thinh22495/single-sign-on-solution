using Models;
using IdentityServer4.EntityFramework.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Repositories.SSOServices.Interfaces;
using Repositories.Contracts;

namespace SSOApi.Controllers
{
    [Route("api/api-scope")]
    [ApiController]
    public class ApiScopeController : ControllerBase
    {
        private readonly IApiScopeServices _apiScopeRepository;

        public ApiScopeController(IApiScopeServices apiScopeRepository)
        {
            _apiScopeRepository = apiScopeRepository;
        }

        [Route("list")]
        [HttpPost]
        public async Task<object> GetAll(ApiScopeRequest requestModel)
        {
            Response res = new Response();
            try
            {
                ApiScopePaging result = await _apiScopeRepository.GetAll(requestModel);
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
                ApiScope result = await _apiScopeRepository.GetById(id);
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
        public async Task<object> Create(ApiScope requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _apiScopeRepository.Create(requestModel);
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
        public async Task<object> Update(ApiScope requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _apiScopeRepository.Update(requestModel);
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
        public async Task<object> UpdateActive(ApiScope requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _apiScopeRepository.UpdateActive(requestModel);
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
        public async Task<object> Delete([FromBody] int id)
        {
            Response res = new Response();
            try
            {
                int result = await _apiScopeRepository.Delete(id);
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

        [Route("list-not-in-client")]
        [HttpPost]
        public async Task<object> GetNotInClient(ApiScopeRequest requestModel)
        {
            Response res = new Response();
            try
            {
                ApiScopePaging result = await _apiScopeRepository.GetNotInClient(requestModel);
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

        [Route("list-not-in-api-resource")]
        [HttpPost]
        public async Task<object> GetNotInApiResource(ApiScopeRequest requestModel)
        {
            Response res = new Response();
            try
            {
                ApiScopePaging result = await _apiScopeRepository.GetNotInApiResource(requestModel);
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
    }
}
