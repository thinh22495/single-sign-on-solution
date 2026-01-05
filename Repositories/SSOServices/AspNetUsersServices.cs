using IdentityModel;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Repositories.SSOServices.Interfaces;
using Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using Models.Entities;
using Repositories.Contracts;
using static IdentityServer4.Models.IdentityResources;
using Utilities;

namespace Repositories.SSOServices
{
    public class AspNetUsersServices : BaseService, IAspNetUsersServices
    {

        private readonly IRepository<AspNetUsers> _aspNetUsersRepository;
        private readonly IRepository<IdentityUserClaim<string>> _aspNetUserClaimsRepository;
        private readonly IRepository<ForgotPassword> _ForgotPasswordRepository;
        private readonly UserManager<AspNetUsers> _userManager;
        public AspNetUsersServices(IUnitOfWork _unitOfWork, IMapper _mapper, UserManager<AspNetUsers> userManager) : base(_unitOfWork, _mapper)
        {
            _aspNetUsersRepository = _unitOfWork.GetRepository<AspNetUsers>();
            _aspNetUserClaimsRepository = _unitOfWork.GetRepository<IdentityUserClaim<string>>();
            _ForgotPasswordRepository = _unitOfWork.GetRepository<ForgotPassword>();
            _userManager = userManager;
        }

        public async Task<AspNetUsersPagingResponse> GetList(AspNetUsersPagingRequest request)
        {
            var data = _aspNetUsersRepository.GetQuery().Where(x => string.IsNullOrEmpty(request.Keywords) || x.UserName.ToLower().Contains(request.Keywords)).AsQueryable();

            return new AspNetUsersPagingResponse()
            {
                //Data = _mapper.Map<List<AspNetUsersResponse>>(await data.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync()),
                Data = _mapper.Map<List<AspNetUsersResponse>>(await data.ToListAsync()),
                recordsTotal = await data.CountAsync()
            };

        }
        public async Task<AspNetUsersPagingResponse> GetListByOrgID(Guid OrgID)
        {
            var data = _aspNetUsersRepository.GetQuery().Where(x => x.OrgId == OrgID).AsQueryable();

            return new AspNetUsersPagingResponse()
            {
                //Data = _mapper.Map<List<AspNetUsersResponse>>(await data.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync()),
                Data = _mapper.Map<List<AspNetUsersResponse>>(await data.ToListAsync()),
                recordsTotal = await data.CountAsync()
            };

        }
        public async Task<AspNetUsersPagingResponse> GetListByOrgParentID(Guid OrgParentID)
        {
            var data = _aspNetUsersRepository.GetQuery().Where(x => x.OrgParentId == OrgParentID).AsQueryable();

            return new AspNetUsersPagingResponse()
            {
                //Data = _mapper.Map<List<AspNetUsersResponse>>(await data.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync()),
                Data = _mapper.Map<List<AspNetUsersResponse>>(await data.ToListAsync()),
                recordsTotal = await data.CountAsync()
            };

        }
        public async Task<List<AspNetUsersResponse>> GetListAdmin()
        {
            var data = _aspNetUsersRepository.GetQuery().Where(x => x.UserType == 2).AsQueryable();
            return _mapper.Map<List<AspNetUsersResponse>>(await data.ToListAsync());

        }
        public async Task<List<AspNetUsersResponse>> GetListAdminByOrgParentID(Guid OrgParentId)
        {
            var data = _aspNetUsersRepository.GetQuery().Where(x => x.OrgParentId == OrgParentId && x.UserType == 2).AsQueryable();
            return _mapper.Map<List<AspNetUsersResponse>>(await data.ToListAsync());

        }

        public async Task<AspNetUsersResponse> GetById(string id)
        {
            var res = await _aspNetUsersRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == id);
            return _mapper.Map<AspNetUsersResponse>(res);
        }

        public async Task<Response> Insert(AspNetUsersResponse request)
        {
            request.CreatedAt = DateTime.Now;

            if (!string.IsNullOrEmpty(request.Email))
            {
                List<AspNetUsers> liUser = await _aspNetUsersRepository.GetQuery().Where(x => x.Email == request.Email).ToListAsync();
                if (liUser.Count > 1)
                {
                    return new Response { code = ResponseCode.ERROR, message = ResponseDetail.dicResponseDetail["DuplicateEmail"] };
                }
            }
            var passwordOptions = new PasswordOptions
            {
                RequireDigit = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa một chữ số hay không
                RequireLowercase = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự ASCII chữ thường hay không
                RequireNonAlphanumeric = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự không phải chữ và số hay không
                RequireUppercase = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự ASCII chữ hoa hay không.
                RequiredLength = 1, // Đặt độ dài mật khẩu tối thiểu là 1 (không yêu cầu độ dài)
                RequiredUniqueChars = 0 // Đặt số ký tự duy nhất tối thiểu là 0 (không yêu cầu ký tự duy nhất)
            };
            _userManager.Options.Password = passwordOptions;
            request.LastAccessed = DateTime.Now;
            var _result = await _userManager.CreateAsync(request, request.Password);
            if (_result.Succeeded)
            {
                await _aspNetUsersRepository.UpdateEntityAsync(request);
                await _unitOfWork.SaveChangesAsync();
                return new Response { code = ResponseCode.SUCCESS, message = ResponseDetail.ADDUSER_SUCCESSDETAIL };
            }
            else
            {
                var errors = new List<string>();
                foreach (var error in _result.Errors)
                {
                    if (ResponseDetail.dicResponseDetail.ContainsKey(error.Code))
                    {
                        errors.Add(ResponseDetail.dicResponseDetail[error.Code].ToString());
                    }
                }
                return new Response { code = ResponseCode.ERROR, message = string.Join(",", errors) };
            }
        }
        public async Task<int> InsertClaim(AspNetUsersResponse request)
        {
            await _aspNetUserClaimsRepository.AddEntityAsync(new IdentityUserClaim<string>()
            {
                UserId = request.Id,
                ClaimType = JwtClaimTypes.Name,
                ClaimValue = string.IsNullOrEmpty(request.Name) ? request.UserName : request.Name,
            });
            await _aspNetUserClaimsRepository.AddEntityAsync(new IdentityUserClaim<string>()
            {
                UserId = request.Id,
                ClaimType = JwtClaimTypes.Email,
                ClaimValue = request.Email,
            });
            await _aspNetUserClaimsRepository.AddEntityAsync(new IdentityUserClaim<string>()
            {
                UserId = request.Id,
                ClaimType = JwtClaimTypes.PhoneNumber,
                ClaimValue = request.PhoneNumber,
            });
            await _aspNetUserClaimsRepository.AddEntityAsync(new IdentityUserClaim<string>()
            {
                UserId = request.Id,
                ClaimType = "org_parent_id",
                ClaimValue = request.OrgParentId != null ? request.OrgParentId.ToString() : "",
            });
            await _aspNetUserClaimsRepository.AddEntityAsync(new IdentityUserClaim<string>()
            {
                UserId = request.Id,
                ClaimType = "org_id",
                ClaimValue = request.OrgId != null ? request.OrgId.ToString() : "",
            });

            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> Update(AspNetUsersResponse request)
        {
            var res = await _aspNetUsersRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == request.Id);

            if (res == null)
                return 0;

            res.PasswordHash = request.PasswordHash;
            res.PhoneNumber = request.PhoneNumber;
            res.Email = string.IsNullOrEmpty(request.Email) ? res.Email : request.Email;
            res.Name = string.IsNullOrEmpty(request.Name) ? res.Name : request.Name;
            res.AdminFlg = request.AdminFlg == null ? res.AdminFlg : request.AdminFlg;
            res.OrgId = request.OrgId == null ? res.OrgId : request.OrgId;
            res.UserType = request.UserType == null ? res.UserType : request.UserType;
            res.UserPermission = request.UserPermission == null ? res.UserPermission : request.UserPermission;


            var claims = await _aspNetUserClaimsRepository.GetQuery().Where(x => x.UserId == request.Id).ToArrayAsync();
            foreach (var item in claims)
            {
                await _aspNetUserClaimsRepository.DeleteEntityAsync(item);
            }

            var arrName = request.Name.Split(' ');
            var givenName = arrName[arrName.Length - 1];
            var familyName = request.Name.Replace(givenName, "").Trim();

            await _aspNetUserClaimsRepository.AddEntityAsync(new IdentityUserClaim<string>()
            {
                UserId = request.Id,
                ClaimType = JwtClaimTypes.Name,
                ClaimValue = request.Name,
            });
            await _aspNetUserClaimsRepository.AddEntityAsync(new IdentityUserClaim<string>()
            {
                UserId = request.Id,
                ClaimType = JwtClaimTypes.GivenName,
                ClaimValue = givenName,
            });
            await _aspNetUserClaimsRepository.AddEntityAsync(new IdentityUserClaim<string>()
            {
                UserId = request.Id,
                ClaimType = JwtClaimTypes.FamilyName,
                ClaimValue = familyName,
            });

            await _aspNetUsersRepository.UpdateEntityAsync(res);
            return await _unitOfWork.SaveChangesAsync();

        }

        public async Task<int> Delete(AspNetUsers request)
        {
            var res = await _aspNetUsersRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == request.Id);
            var resClaim = await _aspNetUserClaimsRepository.GetQuery().Where(x => x.UserId == request.Id).ToListAsync();

            if (res == null)
                return 0;

            await _aspNetUsersRepository.DeleteEntityAsync(res);

            foreach (var item in resClaim)
            {
                await _aspNetUserClaimsRepository.DeleteEntityAsync(item);
            }

            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<Response> ChangePassword(AspNetUsersResponse request)
        {
            AspNetUsers user = await _userManager.FindByIdAsync(request.Id);

            // Cấu hình yêu cầu mật khẩu tùy chỉnh
            var passwordOptions = new PasswordOptions
            {
                RequireDigit = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa một chữ số hay không
                RequireLowercase = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự ASCII chữ thường hay không
                RequireNonAlphanumeric = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự không phải chữ và số hay không
                RequireUppercase = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự ASCII chữ hoa hay không.
                RequiredLength = 1, // Đặt độ dài mật khẩu tối thiểu là 1 (không yêu cầu độ dài)
                RequiredUniqueChars = 0 // Đặt số ký tự duy nhất tối thiểu là 0 (không yêu cầu ký tự duy nhất)
            };

            // Thiết lập cấu hình yêu cầu mật khẩu cho UserManager
            _userManager.Options.Password = passwordOptions;

            // Đổi mật khẩu
            IdentityResult _result = await _userManager.ChangePasswordAsync(user, request.Password, request.PasswordNew);
            if (_result.Succeeded)
            {
                return new Response { code = ResponseCode.SUCCESS, message = ResponseDetail.RESETPASSWORD_SUCCESSDETAIL };
            }
            else
            {
                var errors = new List<string>();
                foreach (var error in _result.Errors)
                {
                    if (ResponseDetail.dicResponseDetail.ContainsKey(error.Code))
                    {
                        errors.Add(ResponseDetail.dicResponseDetail[error.Code].ToString());
                    }
                }
                return new Response { code = ResponseCode.ERROR, message = string.Join(",", errors) };
            }
        }

        public async Task<Response> ResetPassword(AspNetUsersResponse request)
        {
            AspNetUsers user = new AspNetUsers();
            string resetToken = "";
            try
            {
                user = await _userManager.FindByIdAsync(request.Id);
                resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

                var passwordOptions = new PasswordOptions
                {
                    RequireDigit = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa một chữ số hay không
                    RequireLowercase = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự ASCII chữ thường hay không
                    RequireNonAlphanumeric = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự không phải chữ và số hay không
                    RequireUppercase = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự ASCII chữ hoa hay không.
                    RequiredLength = 1, // Đặt độ dài mật khẩu tối thiểu là 1 (không yêu cầu độ dài)
                    RequiredUniqueChars = 0 // Đặt số ký tự duy nhất tối thiểu là 0 (không yêu cầu ký tự duy nhất)
                };
                _userManager.Options.Password = passwordOptions;

                IdentityResult _result = await _userManager.ResetPasswordAsync(user, resetToken, request.PasswordNew);
                if (_result.Succeeded)
                {
                    return new Response { code = ResponseCode.SUCCESS, message = ResponseDetail.RESETPASSWORD_NOTIDETAIL };
                }
                else
                {
                    var errors = new List<string>();
                    foreach (var error in _result.Errors)
                    {
                        if (ResponseDetail.dicResponseDetail.ContainsKey(error.Code))
                        {
                            errors.Add(ResponseDetail.dicResponseDetail[error.Code].ToString());
                        }
                    }
                    return new Response { code = ResponseCode.ERROR, message = string.Join(",", errors) };
                }
            }
            catch (Exception ex)
            {
                return new Response { code = ResponseCode.ERROR, message = $"id:{user.Id} token:{resetToken} erro:{ex.Message}" };
            }
        }
        public async Task<Response> ChangeEmail(AspNetUsersResponse request)
        {
            if (!string.IsNullOrEmpty(request.Email))
            {
                List<AspNetUsers> liUser = await _aspNetUsersRepository.GetQuery().Where(x => x.Id != request.Id && x.Email == request.Email).ToListAsync();
                if (liUser.Count > 0)
                {
                    return new Response { code = ResponseCode.ERROR, message = ResponseDetail.dicResponseDetail["DuplicateEmail"] };
                }
            }

            AspNetUsers user = await _userManager.FindByIdAsync(request.Id);
            Boolean boolPassword = await _userManager.CheckPasswordAsync(user, request.Password);
            if (boolPassword)
            {
                string resetToken = await _userManager.GenerateChangeEmailTokenAsync(user, request.Email);
                IdentityResult _result = await _userManager.ChangeEmailAsync(user, request.Email, resetToken);
                if (_result.Succeeded)
                {
                    return new Response { code = ResponseCode.SUCCESS, message = string.Format(ResponseDetail.CHANGEMAIL_NOTIDETAIL, request.Email) };
                }
                else
                {
                    var errors = new List<string>();
                    foreach (var error in _result.Errors)
                    {
                        if (ResponseDetail.dicResponseDetail.ContainsKey(error.Code))
                        {
                            errors.Add(ResponseDetail.dicResponseDetail[error.Code].ToString());
                        }
                    }
                    return new Response { code = ResponseCode.ERROR, message = string.Join(",", errors) };
                }
            }
            else
            {
                return new Response { code = ResponseCode.ERROR, message = ResponseDetail.dicResponseDetail["PasswordMismatch"] };
            }
        }
        public async Task<AspNetUsersResponse> GetByEmail(string email)
        {
            var res = await _aspNetUsersRepository.GetQuery().FirstOrDefaultAsync(x => x.Email == email);
            return _mapper.Map<AspNetUsersResponse>(res);
        }
        public async Task<AspNetUsersResponse> GetByEmailOrUserName(string value)
        {
            var res = await _aspNetUsersRepository.GetQuery().FirstOrDefaultAsync(x => x.Email == value || x.UserName == value);
            return _mapper.Map<AspNetUsersResponse>(res);
        }
        public async Task<ForgotPassword> GeneratorForgotPassword(AspNetUsersResponse user, int maxSubmit)
        {
            ForgotPassword res = _ForgotPasswordRepository.GetQuery().FirstOrDefault(x => x.Email == user.Email && x.IsProcess == false && x.ExpirationTime >= DateTime.Now);
            if (res == null)
            {
                res = new ForgotPassword();
                res.TokenValue = Guid.NewGuid().ToString();
                res.Email = user.Email;
                res.UserId = user.Id;
                res.ExpirationTime = DateTime.Now.AddDays(1);
                res.IsProcess = false;
                res.NumOfSubmit = 1;
                await _ForgotPasswordRepository.AddEntityAsync(res);
            }
            else
            {
                if (res.NumOfSubmit > maxSubmit)
                {
                    return null;
                }
                else
                {
                    res.NumOfSubmit += 1;
                    res.ExpirationTime = DateTime.Now.AddDays(1);
                    await _ForgotPasswordRepository.UpdateEntityAsync(res);
                }
            }
            await _unitOfWork.SaveChangesAsync();
            return res;
        }
        public async Task<Response> CheckExpireTokenForgetPassword(string token)
        {
            var res = await _ForgotPasswordRepository.GetQuery().FirstOrDefaultAsync(x => x.TokenValue == token);
            if (res == null)
            {
                return new Response { code = ResponseCode.ERROR, message = ResponseDetail.dicResponseDetail["InvalidToken"] };
            }
            else
            {
                if (res.IsProcess == true)
                {
                    return new Response { code = ResponseCode.ERROR, message = ResponseDetail.dicResponseDetail["TokenProcessed"] };
                }
                else if (res.ExpirationTime < DateTime.Now)
                {
                    return new Response { code = ResponseCode.ERROR, message = ResponseDetail.dicResponseDetail["TokenExpired"] };
                }
            }
            return new Response { code = ResponseCode.SUCCESS, message = ResponseDetail.SUCCESSDETAIL };
        }
        public async Task<Response> ResetPasswordToken(AspNetUserForgetPassword request)
        {      
            ForgotPassword forgot = new ForgotPassword();
            AspNetUsers user = new AspNetUsers();
            string resetToken = "";

            try
            {
                forgot =  await _ForgotPasswordRepository.GetQuery().FirstOrDefaultAsync(x => x.TokenValue == request.Token);
                user = await _userManager.FindByEmailAsync(forgot.Email);
                resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordOptions = new PasswordOptions
                {
                    RequireDigit = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa một chữ số hay không
                    RequireLowercase = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự ASCII chữ thường hay không
                    RequireNonAlphanumeric = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự không phải chữ và số hay không
                    RequireUppercase = false, //Nhận hoặc đặt cờ cho biết liệu mật khẩu có phải chứa ký tự ASCII chữ hoa hay không.
                    RequiredLength = 1, // Đặt độ dài mật khẩu tối thiểu là 1 (không yêu cầu độ dài)
                    RequiredUniqueChars = 0 // Đặt số ký tự duy nhất tối thiểu là 0 (không yêu cầu ký tự duy nhất)
                };
                _userManager.Options.Password = passwordOptions;
                
                IdentityResult _result = await _userManager.ResetPasswordAsync(user, resetToken, request.PasswordNew);
                if (_result.Succeeded)
                {
                    forgot.IsProcess = true;
                    await _ForgotPasswordRepository.UpdateEntityAsync(forgot);
                    await _unitOfWork.SaveChangesAsync();

                    return new Response { code = ResponseCode.SUCCESS, message = ResponseDetail.RESETPASSWORD_NOTIDETAIL };
                }
                else
                {
                    var errors = new List<string>();
                    foreach (var error in _result.Errors)
                    {
                        if (ResponseDetail.dicResponseDetail.ContainsKey(error.Code))
                        {
                            errors.Add(ResponseDetail.dicResponseDetail[error.Code].ToString());
                        }
                    }
                    return new Response { code = ResponseCode.ERROR, message = string.Join(",", errors) };
                }
            }
            catch (Exception ex)
            {
                return new Response { code = ResponseCode.ERROR, message = ResponseDetail.RESETPASSWORD_ERRORDETAIL };
            }
        }
        public async Task<int> CountByOrgParentId(Guid org_parent_id)
        {
            return await _aspNetUsersRepository.GetQuery().CountAsync(x => x.OrgParentId == org_parent_id && (x.Status == null || x.Status == true));
        }
    }
}
