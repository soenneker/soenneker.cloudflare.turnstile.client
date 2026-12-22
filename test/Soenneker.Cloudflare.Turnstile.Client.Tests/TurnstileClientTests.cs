using Soenneker.Utils.HttpClientCache;
using System;
using System.Net.Http;
using System.Threading;
using AwesomeAssertions;
using Soenneker.Cloudflare.Turnstile.Client.Abstract;
using Soenneker.Tests.HostedUnit;
using System.Threading.Tasks;


namespace Soenneker.Cloudflare.Turnstile.Client.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class TurnstileClientTests : HostedUnitTest
{
    private readonly ITurnstileClient _util;

    public TurnstileClientTests(Host host) : base(host)
    {
        _util = Resolve<ITurnstileClient>(true);
    }

    [Test]
    public async Task ConcurrentFirstCallsShareOneClient(CancellationToken cancellationToken)
    {
        using var cache = new HttpClientCache();
        await using var provider = new TurnstileClient(cache);
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<System.Net.Http.HttpClient> GetClient()
        {
            await start.Task;
            return await provider.Get(cancellationToken);
        }

        var calls = new Task<System.Net.Http.HttpClient>[16];
        for (int i = 0; i < calls.Length; i++)
            calls[i] = GetClient();

        start.SetResult();
        var clients = await Task.WhenAll(calls);
        foreach (var client in clients)
        {
            if (!ReferenceEquals(clients[0], client))
                throw new InvalidOperationException("Concurrent callers received different clients.");
        }
    }

    [Test]
    public async ValueTask GetClient_should_return_client(CancellationToken cancellationToken)
    {
        HttpClient client = await _util.Get(cancellationToken: cancellationToken);
        client.Should().NotBeNull();
    }
}
