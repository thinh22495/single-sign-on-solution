HƯỚNG DẪN GHÉP SSO CHO .NET Core
--------------------------------------
1) Cài đặt:
Autofac.Extensions.DependencyInjection 8.0.0
IdentityModel 6.0.0
Microsoft.AspNetCore.Authentication.OpenIdConnect 6.0.10
Newtonsoft.Json 13.0.3

2) reference: 

Services

3) config appsettings.json

"apiUrl": "https://localhost:6001",
  "applicationUrl": "https://localhost:44369",
  "redirectSignOutUrl": "https://localhost:44369",
  "AuthenticationSettings": {
    "AuthorityUrl": "https://localhost:5001",
    "ClientId": "mvc",
    "ClientSecret": "secret",
    "Scopes": [ "api1" ],
    "UseHttps": true
  }

4) Tạo file/class: "ConfigurationHelper.cs"

public static class ConfigurationHelper
    {
        private static IConfiguration _configuration;

        public static void Initialize(IConfiguration Configuration)
        {
            _configuration = Configuration;
        }

        public static void ServiceConfig(IServiceCollection services)
        {
            services.Configure<IdentityServerSettings>(_configuration.GetSection("AuthenticationSettings"));

            services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            })
                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options => {
                    options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.SignOutScheme = OpenIdConnectDefaults.AuthenticationScheme;
                    options.Authority = _configuration["AuthenticationSettings:AuthorityUrl"];
                    options.ClientId = _configuration["AuthenticationSettings:ClientId"];
                    options.ClientSecret = _configuration["AuthenticationSettings:ClientSecret"];
                    options.ResponseType = "code";
                    options.SaveTokens = true;
                    options.GetClaimsFromUserInfoEndpoint = true;
                });
        }

        public static void AutofacDependencyConfig(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(typeof(TokenService).Assembly).Where(t => t.Name.EndsWith("Service")).AsImplementedInterfaces();
            // Với các trường hợp ngoại lệ
            //builder.RegisterType<AppConfiguration>().As<IAppConfiguration>();
        }
    }

5) file "Startup.cs":

public IServiceProvider ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();
            services.AddHttpClient();
            services.AddSession();

            ConfigurationHelper.Initialize(Configuration);
            ConfigurationHelper.ServiceConfig(services);

            // In production, the React files will be served from this directory
            services.AddSpaStaticFiles(configuration =>
            {
                configuration.RootPath = "ClientApp/build";
            });

            // Add AutofacDependencyConfig
            var containerBuilder = new ContainerBuilder();
            ConfigurationHelper.AutofacDependencyConfig(containerBuilder);
            containerBuilder.Populate(services);
            return new AutofacServiceProvider(containerBuilder.Build());
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseSession();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseSpaStaticFiles();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapDefaultControllerRoute();
            });

            app.UseSpa(spa =>
            {
                spa.Options.SourcePath = "ClientApp";

                if (env.IsDevelopment())
                {
                    spa.UseReactDevelopmentServer(npmScript: "start");
                }
            });
        }

6) Controller:

private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration, ITokenService tokenService)
        {
            _configuration = configuration;
            _tokenService = tokenService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Login(string redirectUri)
        {
            if (String.IsNullOrWhiteSpace(redirectUri))
            {
                redirectUri = Url.Content("~/quan-ly");
            }

            if (HttpContext.User.Identity.IsAuthenticated)
            {
                Response.Redirect(redirectUri);
            }

            return Challenge(new AuthenticationProperties()
            {
                RedirectUri = Url.Action("SaveToken", "Account", new { redirectUri })
            },
            OpenIdConnectDefaults.AuthenticationScheme);
        }

        public async Task<IActionResult> SaveToken(string redirectUri)
        {
            var tokenResponse = await _tokenService.GetToken(_configuration["AuthenticationSettings:Scopes:0"]);
            SessionCoreHelper.SetObjectAsJson(HttpContext.Session, "accessToken", tokenResponse.AccessToken);

            if (String.IsNullOrWhiteSpace(redirectUri))
            {
                redirectUri = Url.Content("~/quan-ly");
            }

            return Redirect(redirectUri);
        }

        public IActionResult GetToken()
        {
            var token = SessionCoreHelper.GetObjectFromJson<string>(HttpContext.Session, "accessToken");
            ViewBag.Json = token;
            return View("json");
        }

        public async Task<IActionResult> Logout()
        {
            return SignOut(new AuthenticationProperties()
                {
                    RedirectUri = _configuration["redirectSignOutUrl"]
                },
                OpenIdConnectDefaults.AuthenticationScheme,
                CookieAuthenticationDefaults.AuthenticationScheme);
        }

HƯỚNG DẪN GHÉP SSO CHO .NET MVC
--------------------------------------
1) Cài đặt:
IdentityModel 6.0.0
Microsoft.Owin.Security.OpenIdConnect 4.2.2.0
2) reference: 

APIServices

3) config appsettings.json

    <add key="is:AuthenUrl" value="https://localhost:5001/" />
    <add key="is:RedirectUri" value="https://localhost:44363/signin-oidc" />
    <add key="is:LogoutRedirectUri" value="https://localhost:44363" />
    <add key="is:ClientId" value="motcua" />
    <add key="is:ClientSecret" value="secret" />
    <add key="is:Scope" value="api1" />

4) file "Startup.cs":

    app.SetDefaultSignInAsAuthenticationType(CookieAuthenticationDefaults.AuthenticationType);
    app.UseCookieAuthentication(new CookieAuthenticationOptions
    {
        AuthenticationType = "Cookies",
    });
    JwtSecurityTokenHandler.DefaultMapInboundClaims = false;
    app.UseOpenIdConnectAuthentication(
        new OpenIdConnectAuthenticationOptions()
                {
                    AuthenticationType = CookieAuthenticationDefaults.AuthenticationType,
                    Authority = CommonConstants.authenUrl,
                    ClientId = CommonConstants.clientId,
                    ClientSecret = CommonConstants.clientSecret,
                    ResponseType = OpenIdConnectResponseType.IdTokenToken,
                    RedirectUri = CommonConstants.redirectUri,
                    PostLogoutRedirectUri = CommonConstants.logoutRedirectUri,
                    Scope = OpenIdConnectScope.OpenIdProfile,
                    SaveTokens = true,
                    RequireHttpsMetadata = false,
                    TokenValidationParameters = new TokenValidationParameters
                    {
                        NameClaimType = "name"
                    }, // This is to set Identity.Name 
                    SignInAsAuthenticationType = "Cookies",
                    Notifications = new OpenIdConnectAuthenticationNotifications
                    {
                        SecurityTokenValidated = n =>
                        {
                            n.AuthenticationTicket.Identity.AddClaim(new Claim("id_token", n.ProtocolMessage.IdToken));
                            return Task.FromResult(0);
                        },
                        RedirectToIdentityProvider = n =>
                        {
                            if (n.ProtocolMessage.RequestType == OpenIdConnectRequestType.Logout)
                            {
                                var id_token_claim = n.OwinContext.Authentication.User?.FindFirst(OpenIdConnectParameterNames.IdToken);
                                if (id_token_claim != null)
                                {
                                    n.ProtocolMessage.IdTokenHint = id_token_claim.Value;
                                }
                            }
                            return Task.FromResult(0);
                        }
                    }
                }
            ) ;

5) Controller:

    
        private readonly IThongTinQuyenNguoiDungService _ThongTinQuyenNguoiDungService;
        private readonly IAspNetUserRolesService _iAspNetUserRolesService;
        private readonly ITokenService _iTokenService;
        // GET: Authen
        public AuthenController(IThongTinQuyenNguoiDungService ThongTinQuyenNguoiDungService, IAspNetUserRolesService iAspNetUserRolesService, ITokenService iTokenService)
        {
            _ThongTinQuyenNguoiDungService = ThongTinQuyenNguoiDungService;
            _iAspNetUserRolesService = iAspNetUserRolesService;
            _iTokenService = iTokenService;
        }
        public async Task SignIn(string redirectUrl)
        {
            if (string.IsNullOrWhiteSpace(redirectUrl))
            {
                redirectUrl = Url.Content("/home");
            }
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                Response.Redirect(redirectUrl);
            }
            HttpContext.GetOwinContext().Authentication.Challenge(
                new AuthenticationProperties { RedirectUri = Url.Action("SaveToken", "Authen", new { redirectUrl }) });

        }
        public async Task<ActionResult> SaveToken(string redirectUrl)
        {
            var tokenResponse = await _iTokenService.GetToken(CommonConstants.scope);
            SessionControl.AddNormalSession("accessToken", tokenResponse.AccessToken);
            if (!string.IsNullOrWhiteSpace(redirectUrl))
            {
                return Redirect(redirectUrl);
            }
            return RedirectToAction("GetToken", "Authen");
        }
        public async Task<ActionResult> GetToken()
        {
            var accessToken = (string)SessionControl.GetNormalSession("accessToken");
            return Json(accessToken, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> SignOut()
        {
            SessionControl.DeleteNormalSession("accessToken");
            HttpContext.GetOwinContext().Authentication.SignOut(new AuthenticationProperties() { RedirectUri = CommonConstants.logoutRedirectUri }
            , OpenIdConnectAuthenticationDefaults.AuthenticationType, CookieAuthenticationDefaults.AuthenticationType);
            return Redirect("/");
        }
    }