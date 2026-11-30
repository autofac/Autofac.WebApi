// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.WebApi.Test;

public class AutofacWebApiDependencyResolverTests
{
    [Fact]
    public void NullContainerThrowsException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacWebApiDependencyResolver(null));

        Assert.Equal("container", exception.ParamName);
    }

    [Fact]
    public void NullConfigurationActionThrowsException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacWebApiDependencyResolver(new ContainerBuilder().Build(), null));

        Assert.Equal("configurationAction", exception.ParamName);
    }
}
