// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Web.Http.Filters;

namespace Autofac.Integration.WebApi.Test;

public class AuthenticationFilterOverrideWrapperTests
{
    [Fact]
    public void FiltersToOverride_EmptyMetadata()
    {
        var wrapper = new AuthenticationFilterOverrideWrapper(new HashSet<FilterMetadata>());
        Assert.Equal(typeof(IAuthenticationFilter), wrapper.FiltersToOverride);
    }
}
