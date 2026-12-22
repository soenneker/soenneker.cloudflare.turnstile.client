using Soenneker.Cloudflare.Turnstile.Client.Abstract;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.Cloudflare.Turnstile.Client;

/// <inheritdoc cref="ITurnstileClient" />
public sealed class TurnstileClient : ITurnstileClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly string _cacheKey = CreateCacheKey();

    public TurnstileClient(IHttpClientCache httpClientCache)
    {
        _httpClientCache = httpClientCache;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(_cacheKey, cancellationToken: cancellationToken);
    }

    private static string CreateCacheKey()
    {
        Span<byte> bytes = stackalloc byte[16];
        Guid.NewGuid().TryWriteBytes(bytes);
        return System.Buffers.Text.Base64Url.EncodeToString(bytes);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(_cacheKey);
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(_cacheKey);
    }
}
