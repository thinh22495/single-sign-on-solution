using IdentityServer4.Models;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Identity;
using Models.Entities;
using Repositories.SSOServices.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SSO.Utils
{
    public class ProfileService : IProfileService
    {
        protected UserManager<AspNetUsers> _userManager;
        protected IAccServiceServices accServiceServices;

        public ProfileService(UserManager<AspNetUsers> userManager, IAccServiceServices _accServiceServices)
        {
            _userManager = userManager;
            accServiceServices = _accServiceServices;
        }

        public async Task GetProfileDataAsync(ProfileDataRequestContext context)
        {
            // Processing
            var user = await _userManager.GetUserAsync(context.Subject);

            // get city from user
            var cityId = user.OrgParentId;

            // get service from city
            var services = accServiceServices.GetServiceInfoByCity(cityId ?? Guid.Empty);

            var claims = new List<Claim>
            {
                new Claim("org_id", user.OrgId.ToString()),
                new Claim("org_parent_id", user.OrgParentId.ToString()),
                new Claim("user_type", user.UserType != null ? user.UserType.ToString() : "3"), // 1 - System admin | 2 - Org admin | 3 - Nomal user
                new Claim("name", user.Name != null ? user.Name.ToString() : ""),
                new Claim("service", services !=null ? services.port.ToString() : ""),
                new Claim("email", user.Email.ToString()),
                new Claim("created_at", user.CreatedAt.HasValue ? user.CreatedAt.Value.ToString() : ""),
                new Claim("last_access", user.LastAccessed.HasValue ? user.LastAccessed.Value.ToString() : ""),
            };

            context.IssuedClaims.AddRange(claims);
        }

        public async Task IsActiveAsync(IsActiveContext context)
        {
            //>Processing
            var user = await _userManager.GetUserAsync(context.Subject);

            context.IsActive = (user != null) && true;
        }
    }
}
