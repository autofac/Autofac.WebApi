// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Net.Http;

namespace Autofac.Integration.WebApi.Test;

public class HttpRequestMessageProviderTests
{
    [Fact]
    public void Current_MessageSet()
    {
        // Arrange
        var httpRequestMessage = new HttpRequestMessage();

        // Act
        HttpRequestMessageProvider.Current = httpRequestMessage;
        var result = HttpRequestMessageProvider.Current;

        // Assert
        Assert.Same(httpRequestMessage, result);
    }

    [Fact]
    public void Current_MessageNotSet()
    {
        Assert.Null(HttpRequestMessageProvider.Current);
    }
}
