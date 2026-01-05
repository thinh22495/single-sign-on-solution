using SSO.Models;
using SSO.Utils;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SSO.ApiServices;
using Microsoft.AspNetCore.Authorization;
using Models.Entities;
using Repositories.Contracts;

namespace SSO.Controllers
{
    [Authorize]
    public class AppUserController : Controller
    {
        private readonly IAspNetUsersService _iAspNetUserService;
        public AppUserController(IAspNetUsersService iAspNetUserService)
        {
            _iAspNetUserService = iAspNetUserService;
        }
        [Route("users")]
        public async Task<IActionResult> Index()
        {
            return View();
        }
        public async Task<IActionResult> _GetList(AspNetUsersPagingRequest request)
        {
            try
            {   
                var data = await _iAspNetUserService.GetList(request);
                //return Json(new { data = data.Data, recordsTotal = data.recordsTotal, result = "success" });
                return PartialView(data);
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
                throw;
            }
        }
        public async Task<IActionResult> _Detail(string id)
        {
            var model = new AspNetUsersResponse();
            model = await _iAspNetUserService.GetById(id);
            if (model == null)
            {
                model = new AspNetUsersResponse();
            }
            return PartialView(model);
        }
        public async Task<IActionResult> _Save(AspNetUsersResponse request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Id))
                {
                    request.Id = Guid.NewGuid().ToString();
                    request.SecurityStamp = Guid.NewGuid().ToString("N").ToUpper();
                    var result = await _iAspNetUserService.Insert(request);
                    if (result > 0)
                    {
                        return Json(new { result = "success", message = Constants.MSG_ERR_CREATE_SUCCESS });
                    }
                    return Json(new { result = "error", message = Constants.MSG_ERR_CREATE_FAILED });
                }
                else
                {
                    var result = await _iAspNetUserService.Update(request);
                    if (result > 0)
                    {
                        return Json(new { result = "success", message = Constants.MSG_ERR_UPDATE_SUCCESS });
                    }
                    return Json(new { result = "error", message = Constants.MSG_ERR_UPDATE_FAILED });
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = "error", message = ex.Message });
                throw;
            }
        }
        public async Task<IActionResult> _Delete(AspNetUsers request)
        {
            try
            {
                var result = await _iAspNetUserService.Delete(request);
                if (result > 0)
                {
                    return Json(new { result = "success", message = Constants.MSG_ERR_DELETE_SUCCESS });
                }
                return Json(new { result = "error", message = Constants.MSG_ERR_DELETE_FAILED });
            }
            catch (Exception ex)
            {
                return Json(new { result = "error", message = ex.Message });
                throw;
            }
        }
    }
}
