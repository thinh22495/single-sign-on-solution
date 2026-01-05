using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Repositories.SSOServices.Interfaces;
using Utilities;
using Models.Entities;
using Repositories.Contracts;
using System.Collections.Generic;
using static IdentityServer4.Models.IdentityResources;
using IdentityServer4.Events;
using IdentityServer4.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace SSOApi.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class AspNetUsersController : ControllerBase
    {
        private readonly IAspNetUsersServices _iAspNetUserRepository;
        private readonly IPasswordHasher<AspNetUsers> _passwordHasher;
        private readonly UserManager<AspNetUsers> _userManager;
        private readonly SignInManager<AspNetUsers> _signInManager;
        private readonly IEmailHelper _emailHelper;
        private readonly EmailSettings _emailSettings;

        public AspNetUsersController(IAspNetUsersServices iAspNetUserRepository, IPasswordHasher<AspNetUsers> passwordHasher, UserManager<AspNetUsers> userManager, SignInManager<AspNetUsers> signInManager, IEmailHelper emailHelper, EmailSettings emailSettings)
        {
            _iAspNetUserRepository = iAspNetUserRepository;
            _passwordHasher = passwordHasher;
            _userManager = userManager;
            _emailHelper = emailHelper;
            _emailSettings = emailSettings;
            _signInManager = signInManager;
        }
        [HttpPost]
        [Route("list")]
        public async Task<object> GetList(AspNetUsersPagingRequest request)
        {
            Response res = new Response();
            try
            {
                AspNetUsersPagingResponse result = await _iAspNetUserRepository.GetList(request);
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
        [Route("list-by-org-id")]
        public async Task<object> GetListByOrgID(Guid OrgID)
        {
            Response res = new Response();
            try
            {
                AspNetUsersPagingResponse result = await _iAspNetUserRepository.GetListByOrgID(OrgID);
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
        [Route("list-by-org-parent-id")]
        public async Task<object> GetListByOrgParentID(Guid OrgParentID)
        {
            Response res = new Response();
            try
            {
                AspNetUsersPagingResponse result = await _iAspNetUserRepository.GetListByOrgParentID(OrgParentID);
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
        [Route("list-admin")]
        public async Task<object> GetListAdmin()
        {
            Response res = new Response();
            try
            {
                List<AspNetUsersResponse> result = await _iAspNetUserRepository.GetListAdmin();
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
        [Route("list-admin-by-org-parent-id")]
        public async Task<object> GetListAdminByOrgParentID(Guid OrgParentId)
        {
            Response res = new Response();
            try
            {
                List<AspNetUsersResponse> result = await _iAspNetUserRepository.GetListAdminByOrgParentID(OrgParentId);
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
                AspNetUsersResponse result = await _iAspNetUserRepository.GetById(id);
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
        public async Task<object> Insert(AspNetUsersResponse request)
        {
            Response res = new Response();
            try
            {
                request.Password = !string.IsNullOrWhiteSpace(request.Password) ? request.Password : "Abc@123";
                request.Email = !string.IsNullOrWhiteSpace(request.Email) ? request.Email : "";
                request.PhoneNumber = !string.IsNullOrWhiteSpace(request.PhoneNumber) ? request.PhoneNumber : "";
                request.Status = request.Status != null ? request.Status : true;
                res = await _iAspNetUserRepository.Insert(request);
                if (res.code == ResponseCode.SUCCESS)
                {
                    await _iAspNetUserRepository.InsertClaim(request);
                }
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
        public async Task<object> Update(AspNetUsersResponse request)
        {
            Response res = new Response();
            try
            {
                if (!string.IsNullOrWhiteSpace(request.PasswordHash))
                {
                    request.PasswordHash = _passwordHasher.HashPassword(request, request.PasswordHash);
                }
                else
                {
                    request.PasswordHash = null;
                }
                int result = await _iAspNetUserRepository.Update(request);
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
        public async Task<object> Delete(AspNetUsersResponse request)
        {
            Response res = new Response();
            try
            {
                int result = await _iAspNetUserRepository.Delete(request);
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
        [Route("change-password")]
        public async Task<object> ChangePassword(AspNetUsersResponse request)
        {
            Response res = new Response();
            request.PasswordNew = !string.IsNullOrWhiteSpace(request.PasswordNew) ? request.PasswordNew : "Abc@123";
            try
            {
                res = await _iAspNetUserRepository.ChangePassword(request);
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
        [Route("reset-password")]
        public async Task<object> ResetPassword(AspNetUsersResponse request)
        {
            Response res = new Response();
            request.PasswordNew = !string.IsNullOrWhiteSpace(request.PasswordNew) ? request.PasswordNew : "Abc@123";
            try
            {
                res = await _iAspNetUserRepository.ResetPassword(request);
                if (res.code == ResponseCode.SUCCESS)
                {
                    AspNetUsersResponse user = await _iAspNetUserRepository.GetById(request.Id);
                    if (user != null && user.Email != null)
                    {
                        var emailSubject = EmailTemplates.SubjectPasswordReset;
                        var emailBody = EmailTemplates.GeneratePasswordReset(request.PasswordNew);
                        await _emailHelper.SendEmail(user.Email, EmailType.Html, emailSubject, emailBody);
                    }
                }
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
        [Route("change-email")]
        public async Task<object> ChangeEmail(AspNetUsersResponse request)
        {
            Response res = new Response();
            try
            {
                res = await _iAspNetUserRepository.ChangeEmail(request);
                if (res.code == ResponseCode.SUCCESS)
                {
                    var emailSubject = EmailTemplates.SubjectChangeEmail;
                    var emailBody = EmailTemplates.GenerateChangeEmail(request.UrlLogin, request.Email);
                    await _emailHelper.SendEmail(request.Email, EmailType.Html, emailSubject, emailBody);
                }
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
        [Route("reset-password-token")]
        public async Task<object> ResetPasswordToken(AspNetUserForgetPassword request)
        {
            Response res = new Response();
            request.PasswordNew = !string.IsNullOrWhiteSpace(request.PasswordNew) ? request.PasswordNew : "Abc@123";
            try
            {
                res = await _iAspNetUserRepository.ResetPasswordToken(request);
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
        [Route("check-expire-token-forgot-password")]
        public async Task<object> CheckExpireTokenForgetPassword(string token)
        {
            Response res = new Response();
            try
            {
                res = await _iAspNetUserRepository.CheckExpireTokenForgetPassword(token);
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
        [Route("forgot-password")]
        public async Task<object> ForgotPassword(string value, string externalUrl)
        {
            Response res = new Response();
            var user = await _iAspNetUserRepository.GetByEmailOrUserName(value);
            if (user == null)
            {
                res.code = ResponseCode.ERROR;
                res.message = ResponseDetail.dicResponseDetail["ValueNotFound"];
            }
            else
            {
                bool isValidEmail = await _emailHelper.IsValidEmail(user.Email);
                if (!isValidEmail)
                {
                    res.code = ResponseCode.ERROR;
                    res.message = ResponseDetail.dicResponseDetail["InvalidEmail"];
                }
                else
                {
                    ForgotPassword objForgotPassword = await _iAspNetUserRepository.GeneratorForgotPassword(user, _emailSettings.MaxSubmit);
                    if (objForgotPassword == null)
                    {
                        res.code = ResponseCode.ERROR;
                        res.message = ResponseDetail.dicResponseDetail["EmailSubmitLimitExceeded"];
                    }
                    else
                    {
                        //var resetLink = Url.Action("ResetPassword", "Account", new { token = objForgotPassword.TokenValue }, Request.Scheme);
                        var resetLink = string.Format("{0}/Account/ResetPassword?token={1}", externalUrl, objForgotPassword.TokenValue);
                        var emailSubject = EmailTemplates.SubjectPasswordResetEmail;
                        var emailBody = EmailTemplates.GeneratePasswordResetEmail(resetLink);
                        await _emailHelper.SendEmail(user.Email, EmailType.Html, emailSubject, emailBody);

                        res.code = ResponseCode.SUCCESS;
                        res.message = ResponseDetail.SUCCESSDETAIL;
                    }
                }
            }
            return res;
        }
        [HttpGet]
        [Route("count-by-org-parent-id/{org_parent_id}")]
        public async Task<Response> UserCountByOrgParentId(Guid org_parent_id)
        {
            Response res = new Response();
            try
            {
                int count = await _iAspNetUserRepository.CountByOrgParentId(org_parent_id);
                res.result = count;
                res.code = ResponseCode.SUCCESS;
                res.message = ResponseDetail.SUCCESSDETAIL;
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.ERROR;
                res.message = ResponseDetail.ERRORDETAIL;
                res.result = null;
            }
            return res;
        }
        [HttpGet]
        [Route("logout-sso")]
        public async Task<Response> LogoutSSO()
        {
            Response res = new Response();
            try
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
            catch (Exception ex)
            {
                res.code = ResponseCode.ERROR;
                res.message = ResponseDetail.ERRORDETAIL;
            }
            
            return res;    
        } 
    }
}
