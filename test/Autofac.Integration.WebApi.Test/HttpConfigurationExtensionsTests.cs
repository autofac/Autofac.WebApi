// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Net.Http;
using System.Web.Http;
using Autofac.Core.Lifetime;

namespace Autofac.Integration.WebApi.Test;

public class HttpConfigurationExtensionsTests
{
    [Fact]
    public void RegisterHttpRequestMessage_BuiltContainer()
    {
        using var config = new HttpConfiguration();
        var builder = new ContainerBuilder();

        config.RegisterHttpRequestMessage(builder);

        var container = builder.Build();
        Assert.True(container.IsRegistered<HttpRequestMessage>());
    }

    [Fact]
    public void RegisterHttpRequestMessage_CalledTwice()
    {
        using var config = new HttpConfiguration();
        var builder = new ContainerBuilder();

        config.RegisterHttpRequestMessage(builder);
        config.RegisterHttpRequestMessage(builder);

        Assert.Single(config.MessageHandlers.OfType<CurrentRequestHandler>());
    }

    [Fact]
    public async Task RegisterHttpRequestMessage_DisposedScope()
    {
        using var config = new HttpConfiguration();
        var builder = new ContainerBuilder();

        config.RegisterHttpRequestMessage(builder);

        var container = builder.Build();
        Assert.True(container.IsRegistered<HttpRequestMessage>());

        var httpRequestMessage = new HttpRequestMessage
        {
            Content = new StringContent(""),
        };

        HttpRequestMessageProvider.Current = httpRequestMessage;
        var result = HttpRequestMessageProvider.Current;

        using (var scope = container.BeginLifetimeScope(MatchingScopeLifetimeTags.RequestLifetimeScopeTag))
        {
            Assert.Same(result, scope.Resolve<HttpRequestMessage>());
        }

        await result.Content.ReadAsStringAsync();
    }

    [Fact]
    public void RegisterHttpRequestMessage_NewConfiguration()
    {
        using var config = new HttpConfiguration();

        config.RegisterHttpRequestMessage(new ContainerBuilder());

        Assert.Single(config.MessageHandlers.OfType<CurrentRequestHandler>());
    }
}
