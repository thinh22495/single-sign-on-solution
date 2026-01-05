using Models;
using IdentityServer4.EntityFramework.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SSO.ApiServices;
using Repositories.Contracts;

namespace SSO.Controllers
{
    [Authorize]
    public class ApiScopeController : Controller
    {
        private readonly IApiScopeService _apiScopeService;

        public ApiScopeController(IApiScopeService apiScopeService)
        {
            _apiScopeService = apiScopeService;
        }

        #region Views
        [Route("/api-scope")]
        public IActionResult Index()
        {
            return View();
        }
        #endregion Views

        #region PartialViews
        public async Task<IActionResult> _ListApiScopes(ApiScopeRequest requestModel)
        {
            ApiScopePaging resultModel = await _apiScopeService.GetAll(requestModel);
            return PartialView(resultModel);
        }

        public async Task<IActionResult> _FormApiScope( int id)
        {
            ApiScope model = new ApiScope();
            if (id > 0)
            {
                model = await _apiScopeService.GetById(id);
            }
            return PartialView(model);
        }
        #endregion PartialViews

        #region Actions
        public async Task<IActionResult> Save(ApiScope requestModel)
        {
            try
            {
                int result = 0;
                if(requestModel.Id > 0)
                {
                    result = await _apiScopeService.Update(requestModel);
                }
                else
                {
                    result = await _apiScopeService.Create(requestModel);
                }
                if (result > 0)
                {
                    return Json(new { result = "success", message = "Save success" });
                }
                return Json(new { result = "error", message = "Save failed" });
            }
            catch (Exception ex)
            {
                return Json(new { result = "error", message = $"Error: {ex.Message}" });
            }
        }

        public async Task<IActionResult> UpdateActive(ApiScope requestModel)
        {
            try
            {
                int result = 0;
                result = await _apiScopeService.UpdateActive(requestModel);
                if (result > 0)
                {
                    return Json(new { result = "success", message = "Update success" });
                }
                return Json(new { result = "error", message = "Update failed" });
            }
            catch (Exception ex)
            {
                return Json(new { result = "error", message = $"Error: {ex.Message}" });
            }
        }

        public async Task<IActionResult> Delete([FromBody] int id)
        {
            try
            {
                int result = 0;
                result = await _apiScopeService.Delete(id);
                if (result > 0)
                {
                    return Json(new { result = "success", message = "Delete success" });
                }
                return Json(new { result = "error", message = "Delete failed" });
            }
            catch (Exception ex)
            {
                return Json(new { result = "error", message = $"Error: {ex.Message}" });
            }
        }

        public async Task<IActionResult> SelectApiScope(ApiScopeRequest requestModel)
        {
            try
            {
                ApiScopePaging resultModel = await _apiScopeService.GetAll(requestModel);
                List<object> options = new();
                foreach(ApiScope item in resultModel.ListApiScope)
                {
                    options.Add(new
                    {
                        id = item.Name,
                        text = item.Name,
                        data = item
                    });
                }
                return Json(new { 
                    data = options,
                    recordsTotal = resultModel.Total,
                    result = "success", 
                    message = "Load data success" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { result = "error", message = $"Error: {ex.Message}" });
            }
        }
        #endregion Actions
    }
}
