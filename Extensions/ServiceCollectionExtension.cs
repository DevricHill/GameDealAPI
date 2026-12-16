using GameDealAPI.Services.CheapShark;
using GameDealAPI.Services.Steam;

namespace GameDealAPI.Extensions
{
    public static class ServiceCollectionExtension
    {

        public static void AddExternalApiServices(this WebApplicationBuilder builder)
        {
         
            builder.Services.AddHttpClient<ISteamService, SteamService>(client =>
            {
                var baseUrl = builder.Configuration["ExternalApi:SteamStore:BaseUrl"] ??
                throw new InvalidOperationException("Missing Configuration: ExternalApi:SteamStore:BaseUrl");

                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(10);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("GameDealFinder/1.0");

            }              
            );

            builder.Services.AddHttpClient<ICheapSharkService, CheapSharkService>(client =>
            {
                var baseUrl = builder.Configuration["ExternalApi:CheapShark:BaseUrl"] ??
                throw new InvalidOperationException("Missing Configuration: ExternalApi:CheapShark:BaseUrl");

                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(10);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("GameDealFinder/1.0");

            }
            );

            builder.Services.AddMemoryCache();
        }

        


    }
}
