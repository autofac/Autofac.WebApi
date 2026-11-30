// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Integration.WebApi.Test.TestTypes;

namespace Autofac.Integration.WebApi.Test;

public class ControllerTypeKeyTests
{
    [Fact]
    public void Equals_BaseKeyComparedToDerivedKey()
    {
        var baseKey = new ControllerTypeKey(typeof(TestController));
        var derivedKey = new ControllerTypeKey(typeof(TestControllerA));

        Assert.NotEqual(baseKey, derivedKey);
    }

    [Fact]
    public void Equals_DerivedKeyComparedToBaseKey()
    {
        var baseKey = new ControllerTypeKey(typeof(TestController));
        var derivedKey = new ControllerTypeKey(typeof(TestControllerA));

        Assert.Equal(derivedKey, baseKey);
    }
}
