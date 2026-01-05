using IdentityServer4.EntityFramework.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Repositories.SSOServices.Interfaces;
using Repositories.Contracts;

namespace SSOApi.Controllers
{
    [Route("api/identity-resource")]
    [ApiController]
    public class IdentityResourceController : ControllerBase
    {
        private readonly IIdentityResourceServices _identityResourceRepository;

        public IdentityResourceController(IIdentityResourceServices identityResourceRepository)
        {
            _identityResourceRepository = identityResourceRepository;
        }

        [Route("list")]
        [HttpPost]
        public async Task<object> GetAll(IdentityResourceRequest requestModel)
        {
            Response res = new Response();
            try
            {
                IdentityResourcePaging result = await _identityResourceRepository.GetAllAsync(requestModel);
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
                IdentityResource result = await _identityResourceRepository.GetById(id);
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
        public async Task<object> Create(IdentityResource requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _identityResourceRepository.CreateAsync(requestModel);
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
        public async Task<object> Update(IdentityResource requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _identityResourceRepository.Update(requestModel);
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
        public async Task<object> UpdateActive(IdentityResource requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _identityResourceRepository.UpdateActive(requestModel);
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
                int result = await _identityResourceRepository.Delete(id);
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
        public async Task<object> GetNotInClient(IdentityResourceRequest requestModel)
        {
            Response res = new Response();
            try
            {
                IdentityResourcePaging result = await _identityResourceRepository.GetNotInClient(requestModel);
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
