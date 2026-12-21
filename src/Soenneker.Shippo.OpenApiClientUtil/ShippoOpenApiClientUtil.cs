using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Shippo.HttpClients.Abstract;
using Soenneker.Shippo.OpenApiClientUtil.Abstract;
using Soenneker.Shippo.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Shippo.OpenApiClientUtil;

/// <inheritdoc cref="IShippoOpenApiClientUtil" />
public sealed class ShippoOpenApiClientUtil : IShippoOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<ShippoOpenApiClient> _client;

    public ShippoOpenApiClientUtil(IShippoOpenApiHttpClient httpClientUtil, IConfiguration _)
    {
        _client = new AsyncSingleton<ShippoOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (IShippoOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.ToString().TrimEnd('/')
            };

            return new ShippoOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<ShippoOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
