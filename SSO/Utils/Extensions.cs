using System;
using System.Collections.Generic;
using SSO.Models;
using IdentityServer4.Models;
using Microsoft.AspNetCore.Mvc;
using IdentityServer4.EntityFramework.Entities;
using System.Linq;

namespace SSO.Utils
{
    public static class Extensions
    {
        /// <summary>
        /// Checks if the redirect URI is for a native client.
        /// </summary>
        /// <returns></returns>
        public static bool IsNativeClient(this AuthorizationRequest context)
        {
            return !context.RedirectUri.StartsWith("https", StringComparison.Ordinal)
               && !context.RedirectUri.StartsWith("http", StringComparison.Ordinal);
        }

        public static IActionResult LoadingPage(this Controller controller, string viewName, string redirectUri)
        {
            controller.HttpContext.Response.StatusCode = 200;
            controller.HttpContext.Response.Headers["Location"] = "";
            
            return controller.View(viewName, new RedirectViewModel { RedirectUrl = redirectUri });
        }
        public static string GetGrantTypes(int type)
        {
            string grantTypes = "";
            switch (type)
            {
                case 1: //single page app
                    grantTypes += String.Join(",", GrantTypes.CodeAndClientCredentials);
                    break;
                case 2: //web app
                    grantTypes += String.Join(",", GrantTypes.HybridAndClientCredentials);
                    break;
                case 3: //mobile
                    grantTypes += String.Join(",", GrantTypes.CodeAndClientCredentials);
                    break;
                case 4: //legacy
                    grantTypes += String.Join(",", GrantTypes.ImplicitAndClientCredentials);
                    break;
                case 5: //machine
                    grantTypes += String.Join(",", GrantTypes.ClientCredentials);
                    break;
            }

            return grantTypes;
        }
        public static int GetIndexGrantTypes(List<ClientGrantType> type)
        {
            if (String.Join(",", GrantTypes.CodeAndClientCredentials) == String.Join(",", type.Select(x => x.GrantType)))
            {
                return 1;
            }
            if (String.Join(",", GrantTypes.HybridAndClientCredentials) == String.Join(",", type.Select(x => x.GrantType)))
            {
                return 2;
            }
            if (String.Join(",", GrantTypes.CodeAndClientCredentials) == String.Join(",", type.Select(x => x.GrantType)))
            {
                return 3;
            }
            if (String.Join(",", GrantTypes.ImplicitAndClientCredentials) == String.Join(",", type.Select(x => x.GrantType)))
            {
                return 4;
            }
            if (String.Join(",", GrantTypes.ClientCredentials) == String.Join(",", type.Select(x => x.GrantType)))
            {
                return 4;
            }      
            return 0;
        }
        public enum GrantType
        {
            CodeAndClientCredentials = 1,
            WebApp = 2,
            Mobile = 3,
            Legacy = 4,
            Machine = 5
        }

    }
}
