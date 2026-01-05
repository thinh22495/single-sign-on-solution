using SSO.Utils;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using SSO.ApiServices;
using Microsoft.AspNetCore.Authorization;
using Models.Entities;
using Repositories.Contracts;

namespace SSO.Controllers
{
    [Authorize]
    public class AppRoleController : Controller
    {
        private readonly IAspNetRolesService _iAspNetRolesService;
        private readonly IAspNetUserRolesService _iAspNetUserRolesService;
        public AppRoleController(IAspNetRolesService iAspNetRolesService, IAspNetUserRolesService iAspNetUserRolesService)
        {
            _iAspNetRolesService = iAspNetRolesService;
            _iAspNetUserRolesService = iAspNetUserRolesService;
        }
        [Route("roles")]
        public async Task<IActionResult> Index()
        {
            return View();
        }
        public async Task<IActionResult> _GetList(AspNetRolesPagingRequest request)
        {
            try
            {
                var data = await _iAspNetRolesService.GetList(request);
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
            var model = new AspNetRolesResponse();
            model = await _iAspNetRolesService.GetById(id);
            if (model == null)
            {
                model = new AspNetRolesResponse();
            }
            return PartialView(model);
        }
        public async Task<IActionResult> _Save(AspNetRolesResponse request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Id))
                {
                    request.Id = Guid.NewGuid().ToString();
                    var result = await _iAspNetRolesService.Insert(request);
                    if (result > 0)
                    {
                        return Json(new { result = "success", message = Constants.MSG_ERR_CREATE_SUCCESS });
                    }
                    return Json(new { result = "error", message = Constants.MSG_ERR_CREATE_FAILED });
                }
                else
                {
                    var result = await _iAspNetRolesService.Update(request);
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
        public async Task<IActionResult> _Delete(AspNetRoles request)
        {
            try
            {
                var result = await _iAspNetRolesService.Delete(request);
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
        public async Task<IActionResult> _ListUserDetail(AspNetRoles request)
        {
            ViewBag.Id = request.Id;
            return PartialView();
        }
        public async Task<IActionResult> _GetUser(AspNetUserRolesPagingRequest request)
        {
            try
            {
                var data = await _iAspNetUserRolesService.getUserNotInRole(request);
                return PartialView(data);
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
                throw;
            }
        }
        public async Task<IActionResult> _InsertUser(AspNetUserRolesRequest request)
        {
            try
            {
                var listUserIds = request.UserIds.Split(',').ToList();
                var result = await _iAspNetUserRolesService.inserts(request);
                if (result > 0)
                {
                    return Json(new { result = "success", message = Constants.MSG_ERR_CREATE_SUCCESS + " " + result + "/" + listUserIds.Count });

                }
                return Json(new { result = "error", message = Constants.MSG_ERR_CREATE_FAILED });
            }
            catch (Exception ex)
            {
                return Json(new { result = "error", message = ex.Message });
                throw;
            }
        }
        public async Task<IActionResult> _GetUserRole(AspNetUserRolesPagingRequest request)
        {
            try
            {
                var data = await _iAspNetUserRolesService.getUserInRole(request);
                return PartialView(data);
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
                throw;
            }
        }
        public async Task<IActionResult> _DeleteUser(AspNetUserRolesRequest request)
        {
            try
            {
                var listUserIds = request.UserIds.Split(',').ToList();
                var result = await _iAspNetUserRolesService.deletes(request);
                if (result > 0)
                {
                    return Json(new { result = "success", message = Constants.MSG_ERR_DELETE_SUCCESS + " " + result + "/" + listUserIds.Count });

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
