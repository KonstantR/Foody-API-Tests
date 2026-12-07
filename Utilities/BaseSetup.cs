using System;
using RestSharp.Authenticators;
using Foody.API.Tests.DTOs;
using System.Threading.Tasks;
using RestSharp;

namespace Foody.API.Tests.Utilities
{
    public class BaseSetup
    {
        private const string BaseUrl = "http://144.91.123.158:81/api/";

        public static RestClient Client { get; private set; } = null!;
        public static async Task InitializeAsync(string userName, string password)
        {
            var options = new RestClientOptions(BaseUrl);
            Client = new RestClient(options);
            var request = new RestRequest("User/Authentication", Method.Post);
            request.AddJsonBody(new LoginRequestDTO
            {
                UserName = userName,
                Password = password
            });
            var response = await Client.ExecuteAsync<LoginResponseDTO>(request);
            if (!response.IsSuccessful || string.IsNullOrWhiteSpace(response.Data?.AccessToken))
            {
                throw new Exception(
                    $"Login failed. Status: {response.StatusCode}. Response: {response.Content}");
            }
            var token = response.Data!.AccessToken;

            var authenticatedOptions = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            Client = new RestClient(authenticatedOptions);
        }
    }
}
