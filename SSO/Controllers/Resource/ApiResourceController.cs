using IdentityServer4.EntityFramework.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using SSO.ApiServices;
using Repositories.Contracts;

namespace SSO.Controllers
{
    [Authorize]
    public class ApiResourceController : Controller
    {
        private readonly IApiResourceService _apiResourceService;
        private readonly IApiScopeService _apiScopeService;

        public ApiResourceController(IApiResourceService apiResourceService, IApiScopeService apiScopeService)
        {
            _apiResourceService = apiResourceService;
            _apiScopeService = apiScopeService;
        }

        #region Views
        [Route("/api-resource")]
        public IActionResult Index()
        {
            return View();
        }
        #endregion Views

        #region PartialViews
        public async Task<IActionResult> _ListApiResources(ApiResourceRequest requestModel)
        {
            ApiResourcePaging resultModel = await _apiResourceService.GetAll(requestModel);
            return PartialView(resultModel);
        }

        public async Task<IActionResult> _FormApiResource(int id)
        {
            ApiResource model = new ApiResource();
            if (id > 0)
            {
                model = await _apiResourceService.GetById(id);
            }
            return PartialView(model);
        }

        public IActionResult _ApiScopes()
        {
            return PartialView();
        }

        public async Task<IActionResult> _ListApiScopesAvailable(ApiScopeRequest requestModel)
        {
            ApiScopePaging resultModel = await _apiScopeService.GetNotInApiResource(requestModel);
            return PartialView(resultModel);
        }

        public async Task<IActionResult> _ListApiScopesAssigned(ApiResourceRequest requestModel)
        {
            ApiResourcePaging resultModel = await _apiResourceService.GetApiScopeByApiResource(requestModel);
            return PartialView(resultModel);
        }
        #endregion PartialViews

        #region Actions
        public async Task<IActionResult> Save(ApiResource requestModel)
        {
            try
            {
                int result = 0;
                if(requestModel.Id > 0)
                {
                    result = await _apiResourceService.Update(requestModel);
                }
                else
                {
                    result = await _apiResourceService.Create(requestModel);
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

        public async Task<IActionResult> UpdateActive(ApiResource requestModel)
        {
            try
            {
                int result = 0;
                result = await _apiResourceService.UpdateActive(requestModel);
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
                result = await _apiResourceService.Delete(id);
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

        public async Task<IActionResult> CreateScope(ApiResourceRequest requestModel)
        {
            try
            {
                int result = await _apiResourceService.CreateScope(requestModel);
                if (result > 0)
                {
                    return Json(new { result = "success", message = "Create success" });
                }
                return Json(new { result = "error", message = "Create failed" });
            }
            catch (Exception ex)
            {
                return Json(new { result = "error", message = $"Error: {ex.Message}" });
            }
        }

        public async Task<IActionResult> DeleteScope(ApiResourceRequest requestModel)
        {
            try
            {
                int result = await _apiResourceService.DeleteScope(requestModel);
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
        #endregion Actions
    }
}
