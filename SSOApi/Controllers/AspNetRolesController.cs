using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Repositories.SSOServices.Interfaces;
using Repositories.Contracts;

namespace SSOApi.Controllers
{
    [Route("api/role")]
    [ApiController]
    public class AspNetRolesController : ControllerBase
    {
        private readonly IAspNetRolesServices _aspNetRolesServices;
        public AspNetRolesController(IAspNetRolesServices aspNetRolesServices)
        {
            _aspNetRolesServices = aspNetRolesServices;
        }

        [HttpPost]
        [Route("list")]
        public async Task<object> GetList(AspNetRolesPagingRequest request)
        {
            Response res = new Response();
            try
            {
                AspNetRolesPagingResponse result = await _aspNetRolesServices.GetList(request);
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

        [HttpGet]
        [Route("detail")]
        public async Task<object> GetById(string id)
        {
            Response res = new Response();
            try
            {
                AspNetRolesResponse result = await _aspNetRolesServices.GetById(id);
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

        [HttpPost]
        [Route("insert")]
        public async Task<object> Insert(AspNetRolesResponse request)
        {
            Response res = new Response();
            try
            {
                int result = await _aspNetRolesServices.Insert(request);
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

        [HttpPut]
        [Route("update")]
        public async Task<object> Update(AspNetRolesResponse request)
        {
            Response res = new Response();
            try
            {
                int result = await _aspNetRolesServices.Update(request);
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

        [HttpDelete]
        [Route("delete")]
        public async Task<object> Delete(AspNetRolesResponse request)
        {
            Response res = new Response();
            try
            {
                int result = await _aspNetRolesServices.Delete(request);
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
