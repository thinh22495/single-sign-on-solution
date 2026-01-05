using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Repositories.SSOServices.Interfaces;
using Models.Entities;
using Repositories.Contracts;

namespace SSOApi.Controllers
{
    [Route("api/user-role")]
    [ApiController]
    public class AspNetUserRolesController : ControllerBase
    {
        private readonly IAspNetUserRolesServices _iAspNetUserRolesRepository;
        public AspNetUserRolesController(IAspNetUserRolesServices iAspNetUserRolesRepository)
        {
            _iAspNetUserRolesRepository = iAspNetUserRolesRepository;
        }
        [Route("list-user-in-role")]
        [HttpPost]
        public async Task<object> GetUserInRole(AspNetUserRolesPagingRequest request)
        {
            Response res = new Response();
            try
            {
                AspNetUserRolesPagingResponse result = await _iAspNetUserRolesRepository.GetUserInRole(request);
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
        [Route("list-user-not-in-role")]
        [HttpPost]
        public async Task<object> GetUserNotInRole(AspNetUserRolesPagingRequest request)
        {
            Response res = new Response();
            try
            {
                AspNetUserRolesPagingResponse result = await _iAspNetUserRolesRepository.GetUserNotInRole(request);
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
        [Route("inserts")]
        [HttpPost]
        public async Task<object> Inserts(AspNetUserRolesRequest request)
        {
            Response res = new Response();
            try
            {
                int result = await _iAspNetUserRolesRepository.Inserts(request);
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
        [Route("deletes")]
        [HttpDelete]
        public async Task<object> Deletes(AspNetUserRolesRequest request)
        {
            Response res = new Response();
            try
            {
                int result = await _iAspNetUserRolesRepository.Deletes(request);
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
