using IdentityModel.Client;
using Microsoft.Extensions.Options;
using SSO.ApiServices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SSO.ApiServices
{
    public class TokenService : ITokenService
    {
        private readonly IOptions<IdentityServerSettings> _identityServerSettings;
        private readonly DiscoveryDocumentResponse _discoveryDocumentResponse;
        private readonly HttpClient _httpClient;

        public TokenService(IOptions<IdentityServerSettings> identityServerSettings)
        {
            _identityServerSettings = identityServerSettings;
            _httpClient = new HttpClient();
            _discoveryDocumentResponse = _httpClient.GetDiscoveryDocumentAsync(_identityServerSettings.Value.AuthorityUrl).Result;

            if (_discoveryDocumentResponse.IsError)
            {
                Debug.WriteLine($"Unable to get discovery document: {_discoveryDocumentResponse.Exception}");
            }
        }

        public async Task<TokenResponse> GetToken(string scope)
        {
            var tokenResponse = await _httpClient.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest()
            {
                Address = _discoveryDocumentResponse.TokenEndpoint,
                ClientId = _identityServerSettings.Value.ClientId,
                ClientSecret = _identityServerSettings.Value.ClientSecret,
                Scope = scope
            });

            if (tokenResponse.IsError)
            {
                Debug.WriteLine($"Unable to get token: {tokenResponse.Exception}");
            }

            return tokenResponse;
        }
    }
}
