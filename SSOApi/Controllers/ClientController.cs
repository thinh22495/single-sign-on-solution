using Models;
using IdentityServer4.EntityFramework.Entities;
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
    [Route("api/client")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientServices _clientRepository;

        public ClientController(IClientServices clientRepository)
        {
            _clientRepository = clientRepository;
        }

        [Route("list")]
        [HttpPost]
        public async Task<object> GetAll(ClientRequest requestModel)
        {
            Response res = new Response();
            try
            {
                ClientPaging result = await _clientRepository.GetAll(requestModel);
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
                Client result = await _clientRepository.GetById(id);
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

        [Route("{clientId}/logout-uris")]
        [HttpGet]
        public async Task<object> GetLogoutUrisByClient(int clientId)
        {
            Response res = new Response();
            try
            {
                List<ClientPostLogoutRedirectUri> result = await _clientRepository.GetLogoutUrisByClient(clientId);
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

        [Route("{clientId}/redirect-uris")]
        [HttpGet]
        public async Task<object> GetRedirectUrisByClient(int clientId)
        {
            Response res = new Response();
            try
            {
                List<ClientRedirectUri> result = await _clientRepository.GetRedirectUrisByClient(clientId);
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
        public async Task<object> Create(AppClient requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.Create(requestModel);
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
        public async Task<object> Update(Client requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.Update(requestModel);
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
        public async Task<object> UpdateActive(Client requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.UpdateActive(requestModel);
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
                int result = await _clientRepository.Delete(id);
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

        [Route("create-redirect-url")]
        [HttpPost]
        public async Task<object> CreateRedirectUrl(ClientRedirectUri requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.CreateRedirectUrl(requestModel);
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

        [Route("update-redirect-url")]
        [HttpPut]
        public async Task<object> UpdateRedirectUrl(ClientRedirectUri requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.UpdateRedirectUrl(requestModel);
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

        [Route("delete-redirect-url/{id}")]
        [HttpDelete]
        public async Task<object> DeleteRedirectUrl(int id)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.DeleteRedirectUrl(id);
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

        [Route("create-logout-url")]
        [HttpPost]
        public async Task<object> CreateLogoutUrl(ClientPostLogoutRedirectUri requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.CreateLogoutUrl(requestModel);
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

        [Route("update-logout-url")]
        [HttpPut]
        public async Task<object> UpdateLogoutUrl(ClientPostLogoutRedirectUri requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.UpdateLogoutUrl(requestModel);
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

        [Route("delete-logout-url/{id}")]
        [HttpDelete]
        public async Task<object> DeleteLogoutUrl(int id)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.DeleteLogoutUrl(id);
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

        [Route("list-identity-resource-by-client")]
        [HttpPost]
        public async Task<object> GetIdentityResourceByClient(ClientRequest requestModel)
        {
            Response res = new Response();
            try
            {
                ClientPaging result = await _clientRepository.GetIdentityResourceByClient(requestModel);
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

        [Route("list-api-scope-by-client")]
        [HttpPost]
        public async Task<object> GetApiScopeByClient(ClientRequest requestModel)
        {
            Response res = new Response();
            try
            {
                ClientPaging result = await _clientRepository.GetApiScopeByClient(requestModel);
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

        [Route("create-scope")]
        [HttpPost]
        public async Task<object> CreateScope(ClientRequest requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.CreateScope(requestModel);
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

        [Route("delete-scope")]
        [HttpDelete]
        public async Task<object> DeleteScope(ClientRequest requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.DeleteScope(requestModel);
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

        [Route("{clientId}/client-secret")]
        [HttpGet]
        public async Task<object> GetSecretByClient(int clientId)
        {
            Response res = new Response();
            try
            {
                List<ClientSecret> result = await _clientRepository.GetSecretByClient(clientId);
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

        [Route("create-client-secret")]
        [HttpPost]
        public async Task<object> CreateClientSecret(ClientSecret requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.CreateClientSecret(requestModel);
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

        [Route("update-client-secret")]
        [HttpPut]
        public async Task<object> UpdateClientSecret(ClientSecret requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.UpdateClientSecret(requestModel);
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

        [Route("delete-client-secret")]
        [HttpDelete]
        public async Task<object> DeleteClientSecret(ClientRequest requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.DeleteClientSecret(requestModel);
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

        [Route("{clientId}/client-grant-type")]
        [HttpGet]
        public async Task<object> GetGrantTypeByClient(int clientId)
        {
            Response res = new Response();
            try
            {
                List<ClientGrantType> result = await _clientRepository.GetGrantTypeByClient(clientId);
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

        [Route("create-client-grant-type")]
        [HttpPost]
        public async Task<object> CreateClientGrantType(ClientRequest requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.CreateClientGrantType(requestModel);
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

        [Route("update-token-settings")]
        [HttpPut]
        public async Task<object> UpdateTokenSettings(Client requestModel)
        {
            Response res = new Response();
            try
            {
                int result = await _clientRepository.UpdateTokenSettings(requestModel);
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
    }
}
