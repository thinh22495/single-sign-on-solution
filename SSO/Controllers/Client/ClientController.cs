using Models;
using SSO.Utils;
using IdentityServer4.EntityFramework.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SSO.ApiServices;
using Models.Entities;
using Repositories.Contracts;

namespace SSO.Controllers
{
    [Authorize]
    public class ClientController : Controller
    {
        private readonly IClientService _clientService;
        private readonly IIdentityResourceService _identityResourceService;
        private readonly IApiScopeService _apiScopeService;

        public ClientController(IClientService clientService, IIdentityResourceService identityResourceService, IApiScopeService apiScopeService)
        {
            _clientService = clientService;
            _identityResourceService = identityResourceService;
            _apiScopeService = apiScopeService;
        }

        #region Views
        [Route("clients")]
        public IActionResult Index()
        {
            return View();
        }
        #endregion Views

        #region PartialViews
        public async Task<IActionResult> _ListClients(ClientRequest requestModel)
        {
            ClientPaging resultModel = await _clientService.GetAll(requestModel);
            return PartialView(resultModel);
        }

        public IActionResult _FormAddClient()
        {
            return PartialView(new AppClient());
        }

        public IActionResult _FormEditClient(int id)
        {
            ViewBag.ClientId = id;
            return PartialView();
        }

        public async Task<IActionResult> _FormDetails(int id)
        {
            Client model = new();
            if (id > 0)
            {
                model = await _clientService.GetById(id);
            }
            return PartialView(model);
        }

        public IActionResult _RedirectURLs()
        {
            return PartialView();
        }

        public async Task<IActionResult> _ListRedirectURLs(int id)
        {
            List<ClientRedirectUri> resultModel = await _clientService.GetRedirectUrisByClient(id);
            return PartialView(resultModel);
        }

        public IActionResult _LogoutURLs()
        {
            return PartialView();
        }

        public async Task<IActionResult> _ListLogoutURLs(int id)
        {
            List<ClientPostLogoutRedirectUri> resultModel = await _clientService.GetLogoutUrisByClient(id);
            return PartialView(resultModel);
        }

        public IActionResult _IdentityResources()
        {
            return PartialView();
        }

        public async Task<IActionResult> _ListIdentityResourcesAvailable(IdentityResourceRequest requestModel)
        {
            IdentityResourcePaging resultModel = await _identityResourceService.GetNotInClient(requestModel);
            return PartialView(resultModel);
        }

        public async Task<IActionResult> _ListIdentityResourcesAssigned(ClientRequest requestModel)
        {
            ClientPaging resultModel = await _clientService.GetIdentityResourceByClient(requestModel);
            return PartialView(resultModel);
        }

        public IActionResult _ProtectedResources()
        {
            return PartialView();
        }

        public async Task<IActionResult> _ListProtectedResourcesAvailable(ApiScopeRequest requestModel)
        {
            ApiScopePaging resultModel = await _apiScopeService.GetNotInClient(requestModel);
            return PartialView(resultModel);
        }

        public async Task<IActionResult> _ListProtectedResourcesAssigned(ClientRequest requestModel)
        {
            ClientPaging resultModel = await _clientService.GetApiScopeByClient(requestModel);
            return PartialView(resultModel);
        }

        public IActionResult _ClientSecret()
        {
            return PartialView();
        }

        public async Task<IActionResult> _ListClientSecret(int id)
        {
            List<ClientSecret> resultModel = await _clientService.GetSecretByClient(id);
            return PartialView(resultModel);
        }

        public async Task<IActionResult> _GrantTypes(int id)
        {
            List<ClientGrantType> resultModel = await _clientService.GetGrantTypeByClient(id);
            return PartialView(resultModel);
        }

        public async Task<IActionResult> _TokenSettings(int id)
        {
            if (id > 0)
            {
                Client model = new();
                model = await _clientService.GetById(id);
                return PartialView(model);
            }
            else { return PartialView();}
        }
        #endregion PartialViews

        #region Actions
        public async Task<IActionResult> GetClientById(int id)
        {
            try
            {
                if (id > 0)
                {
                    Client model = await _clientService.GetById(id);
                    if (model != null)
                    {
                        return Json(new { result = "success", message = $"Success" });
                    }
                    else
                    {
                        return Json(new { result = "error", message = "Not found client" });
                    }
                }
                return Json(new { result = "error", message = "Not found client" });
            }
            catch (Exception ex)
            {
                return Json(new { result = "error", message = $"Error: {ex.Message}" });
            }
        }

        public async Task<IActionResult> Create(AppClient requestModel)
        {
            try
            {
                requestModel.GrantTypes = Extensions.GetGrantTypes(requestModel.GrantType);
                int result = await _clientService.Create(requestModel);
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

        public async Task<IActionResult> Update(Client requestModel)
        {
            try
            {
                int result = await _clientService.Update(requestModel);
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

        public async Task<IActionResult> UpdateTokenSettings(Client requestModel)
        {
            try
            {
                int result = await _clientService.UpdateTokenSettings(requestModel);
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

        public async Task<IActionResult> UpdateActive(Client requestModel)
        {
            try
            {
                int result = 0;
                result = await _clientService.UpdateActive(requestModel);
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

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                int result = await _clientService.Delete(id);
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

        public async Task<IActionResult> SaveRedirectUrl(ClientRedirectUri requestModel)
        {
            try
            {
                int result = 0;
                if (requestModel.Id > 0)
                {
                    result = await _clientService.UpdateRedirectUrl(requestModel);
                }
                else
                {
                    result = await _clientService.CreateRedirectUrl(requestModel);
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

        public async Task<IActionResult> DeleteRedirectUrl(int id)
        {
            try
            {
                int result = await _clientService.DeleteRedirectUrl(id);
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

        public async Task<IActionResult> SaveLogoutUrl(ClientPostLogoutRedirectUri requestModel)
        {
            try
            {
                int result = 0;
                if (requestModel.Id > 0)
                {
                    result = await _clientService.UpdateLogoutUrl(requestModel);
                }
                else
                {
                    result = await _clientService.CreateLogoutUrl(requestModel);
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

        public async Task<IActionResult> DeleteLogoutUrl(int id)
        {
            try
            {
                int result = await _clientService.DeleteLogoutUrl(id);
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

        public async Task<IActionResult> CreateScope(ClientRequest requestModel)
        {
            try
            {
                int result = await _clientService.CreateScope(requestModel);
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

        public async Task<IActionResult> DeleteScope(ClientRequest requestModel)
        {
            try
            {
                int result = await _clientService.DeleteScope(requestModel);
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

        public async Task<IActionResult> SaveClientSecret(ClientSecret requestModel)
        {
            try
            {
                int result = 0;
                requestModel.Description = requestModel.Value;
                requestModel.Value = IdentityServer4.Models.HashExtensions.Sha256(requestModel.Value);
                if (requestModel.Id > 0)
                {
                    result = await _clientService.UpdateClientSecret(requestModel);
                }
                else
                {
                    result = await _clientService.CreateClientSecret(requestModel);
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

        public async Task<IActionResult> DeleteClientSecret(ClientRequest requestModel)
        {
            try
            {
                int result = await _clientService.DeleteClientSecret(requestModel);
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

        [HttpPost]
        public async Task<IActionResult> CreateClienGrantType(ClientRequest requestModel)
        {
            try
            {
                int result = 0;
                requestModel.StrGrantTypes = Extensions.GetGrantTypes(requestModel.GrantType);
                result = await _clientService.CreateClientGrantType(requestModel);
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
        #endregion Actions
    }
}
