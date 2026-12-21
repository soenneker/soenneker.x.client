using System;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Utils.HttpClientCache;

namespace Soenneker.X.Client.Tests;

public sealed class ClientIsolationTests
{
    [Test]
    public async Task Clients_are_reused_only_within_the_same_provider(CancellationToken cancellationToken)
    {
        using var cache = new HttpClientCache();

        await using var first = new XHttpClient(cache);
        await using var second = new XHttpClient(cache);
        var client = await first.Get(cancellationToken: cancellationToken);
        if (client != await first.Get(cancellationToken: cancellationToken) || client == await second.Get(cancellationToken: cancellationToken))
            throw new InvalidOperationException("Unexpected cache sharing.");
    }
}
