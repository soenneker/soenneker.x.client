using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.X.Client.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.X.Client;

///<inheritdoc cref="IXHttpClient"/>
public sealed class XHttpClient : IXHttpClient
{
    private readonly IHttpClientCache _httpClientCache;

    private static readonly string _prefix = nameof(XHttpClient) + "-" + System.Security.Cryptography.RandomNumberGenerator.GetHexString(16, lowercase: true);
    private static long _nextId;
    private readonly string _clientId = string.Create(_prefix.Length + 16, Interlocked.Increment(ref _nextId), static (buffer, id) =>
    {
        _prefix.AsSpan().CopyTo(buffer);
        id.TryFormat(buffer[_prefix.Length..], out _, "x16");
    });

    private static readonly Uri _prodBaseUri = new("https://api.x.com/2/", UriKind.Absolute);

    public XHttpClient(IHttpClientCache httpClientCache)
    {
        _httpClientCache = httpClientCache;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(_clientId, _prodBaseUri, static baseUri => new HttpClientOptions
        {
            BaseAddress = baseUri
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(_clientId);
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(_clientId);
    }
}
