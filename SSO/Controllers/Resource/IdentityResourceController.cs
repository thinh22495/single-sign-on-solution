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
    public class IdentityResourceController : Controller
    {
        private readonly IIdentityResourceService _identityResourceService;

        public IdentityResourceController(IIdentityResourceService identityResourceService)
        {
            _identityResourceService = identityResourceService;
        }

        #region Views
        [Route("/identity-resource")]
        public IActionResult Index()
        {
            return View();
        }
        #endregion Views

        #region PartialViews
        public async Task<IActionResult> _ListIdentityResources(IdentityResourceRequest requestModel)
        {
            IdentityResourcePaging resultModel = await _identityResourceService.GetAll(requestModel);
            return PartialView(resultModel);
        }

        public async Task<IActionResult> _FormIdentityResource(int id)
        {
            IdentityResource model = new IdentityResource();
            if (id > 0)
            {
                model = await _identityResourceService.GetById(id);
            }
            return PartialView(model);
        }
        #endregion PartialViews

        #region Actions
        public async Task<IActionResult> Save(IdentityResource requestModel)
        {
            try
            {
                int result = 0;
                if(requestModel.Id > 0)
                {
                    result = await _identityResourceService.Update(requestModel);
                }
                else
                {
                    result = await _identityResourceService.Create(requestModel);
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

        public async Task<IActionResult> UpdateActive(IdentityResource requestModel)
        {
            try
            {
                int result = 0;
                result = await _identityResourceService.UpdateActive(requestModel);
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
                result = await _identityResourceService.Delete(id);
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

        public async Task<IActionResult> SelectIdentityResource(IdentityResourceRequest requestModel)
        {
            try
            {
                IdentityResourcePaging resultModel = await _identityResourceService.GetAll(requestModel);
                List<object> options = new();
                foreach (IdentityResource item in resultModel.ListIdentityResource)
                {
                    options.Add(new
                    {
                        id = item.Name,
                        text = item.Name,
                        data = item
                    });
                }
                return Json(new
                {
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
