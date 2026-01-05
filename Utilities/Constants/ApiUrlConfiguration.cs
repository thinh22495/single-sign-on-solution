using Microsoft.Extensions.Configuration;
using System;

namespace Utilities
{
    public interface IApiUrlConfiguration
    {
        string GetApiUrlCore();
        string GetApiUrlSSO();
        string GetApiUrlGateway();
    }
    public class ApiUrlConfiguration : IApiUrlConfiguration
    {
        private readonly IConfiguration _configuration;

        public ApiUrlConfiguration(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        public string GetApiUrlCore()
        {
            return _configuration["Api:Core"];
        }

        public string GetApiUrlSSO()
        {
            return _configuration["Api:SSO"];
        }
        public string GetUrlSSO()
        {
            return _configuration["Api:SSO"];
        }
        public string GetApiUrlGateway()
        {
            return _configuration["Api:Gateway"];
        }
    }
}
