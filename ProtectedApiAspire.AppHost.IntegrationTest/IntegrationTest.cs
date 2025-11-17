using Microsoft.Extensions.Logging;

namespace ProtectedApiAspire.AppHost.IntegrationTest.Tests
{
    public class IntegrationTest
    {
        private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);
        
        [Fact]
        public async Task GetWebResourceRootReturnsOkStatusCode()
        {
            // Arrange
            var cancellationToken = TestContext.Current.CancellationToken;
            var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.ProtectedApiAspire_AppHost>(cancellationToken);
            appHost.Services.AddLogging(logging =>
            {
                logging.SetMinimumLevel(LogLevel.Debug);
                // Override the logging filters from the app's configuration
                logging.AddFilter(appHost.Environment.ApplicationName, LogLevel.Debug);
                logging.AddFilter("Aspire.", LogLevel.Debug);
                // To output logs to the xUnit.net ITestOutputHelper, consider adding a package from https://www.nuget.org/packages?q=xunit+logging
            });
            appHost.Services.ConfigureHttpClientDefaults(clientBuilder =>
            {
                clientBuilder.AddStandardResilienceHandler();
            });

            await using var app = await appHost.BuildAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);
            await app.StartAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);

            // Act
            using var httpClient = app.CreateHttpClient("protectedapiaspire");
            var accessToken = await GetAccessToken();
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
            await app.ResourceNotifications.WaitForResourceHealthyAsync("protectedapiaspire", cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);
            using var response = await httpClient.GetAsync("/weatherforecast", cancellationToken);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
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
