// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.WebApi.Test;

public class AutofacWebApiDependencyScopeTests
{
    [Fact]
    public void NullContainerThrowsException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacWebApiDependencyScope(null));

        Assert.Equal("lifetimeScope", exception.ParamName);
    }
}
