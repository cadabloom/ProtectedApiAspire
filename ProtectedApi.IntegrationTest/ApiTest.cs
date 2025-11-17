using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace ProtectedApi.IntegrationTest
{
    public class ApiTest : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        
        public ApiTest(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task ProtectedApi_Returns_Ok()
        {
            // Arrange
            var requestUri = $"/weatherforecast";

            // Act
            var client = _factory.CreateClient();
            var accessToken = await GetAccessToken();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            var response = await client.GetAsync(requestUri, TestContext.Current.CancellationToken);

            // Assert
            response.EnsureSuccessStatusCode();
        }

        public async Task<string> GetAccessToken()
        {
            var tenantId = "80508d4a-0f00-4afd-9b08-e1f0b943937e";
            var clientId = "da397d20-d00c-4f41-a433-d054aa95c87e";
            var secret = "F_m8Q~gDJ5~xwIlhTkOtVoff4_B1uZaUp-3LjbLO";
            var scope = "api://ee9bead0-9e7a-44cd-b9fc-cadcd6e6a2e8/.default";
            Microsoft.Identity.Client.IConfidentialClientApplication client;
            client = Microsoft.Identity.Client.ConfidentialClientApplicationBuilder.Create(clientId)
                .WithAuthority(string.Format("https://login.microsoftonline.com/{0}/v2.0", tenantId))
                .WithClientSecret(secret)
                .Build();

            Microsoft.Identity.Client.AuthenticationResult authResult = await client.AcquireTokenForClient(new[] { scope })
               .ExecuteAsync();

            return authResult.AccessToken;
        }
    }
}
