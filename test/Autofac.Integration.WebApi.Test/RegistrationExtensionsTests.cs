// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.ComponentModel;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Autofac.Builder;
using Autofac.Integration.WebApi.Test.TestTypes;

namespace Autofac.Integration.WebApi.Test;

public class RegistrationExtensionsTests
{
    [Fact]
    public void AsModelBinderForTypes_AllTypesNull()
    {
        var builder = new ContainerBuilder();
        var registration = builder.RegisterType<TestModelBinder>();
        Assert.Throws<ArgumentException>(() => registration.AsModelBinderForTypes(null, null, null));
    }

    [Fact]
    public void AsModelBinderForTypes_EmptyTypeList()
    {
        var types = Array.Empty<Type>();
        var builder = new ContainerBuilder();
        var registration = builder.RegisterType<TestModelBinder>();
        Assert.Throws<ArgumentException>(() => registration.AsModelBinderForTypes(types));
    }

    [Fact]
    public void AsModelBinderForTypes_NullRegistration()
    {
        IRegistrationBuilder<RegistrationExtensionsTests, ConcreteReflectionActivatorData, SingleRegistrationStyle> registration = null;
        Assert.Throws<ArgumentNullException>(() => registration.AsModelBinderForTypes(typeof(TestModel1)));
    }

    [Fact]
    public void AsModelBinderForTypes_NullTypeList()
    {
        Type[] types = null;
        var builder = new ContainerBuilder();
        var registration = builder.RegisterType<TestModelBinder>();
        Assert.Throws<ArgumentNullException>(() => registration.AsModelBinderForTypes(types));
    }

    [Fact]
    public void AsWebApiActionFilterForAllControllers_NonFilterService()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentException>(
            () => builder.RegisterInstance(new object()).AsWebApiActionFilterForAllControllers());

        Assert.Equal("registration", exception.ParamName);
        Assert.StartsWith(
            "The type 'System.Object' must be assignable to 'Autofac.Integration.WebApi.IAutofacActionFilter'" +
            " or 'Autofac.Integration.WebApi.IAutofacContinuationActionFilter'.",
            exception.Message,
            StringComparison.CurrentCulture);
    }

    [Fact]
    public void AsWebApiActionFilterFor_NonFilterService()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentException>(
            () => builder.RegisterInstance(new object()).AsWebApiActionFilterFor<TestController>());

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsWebApiActionFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestActionFilter(c.Resolve<ILogger>())).AsWebApiActionFilterFor<TestController>(null));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void AsWebApiActionFilterWhere_GlobalScope()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<InvalidEnumArgumentException>(
            () => builder.Register(c => new TestActionFilter(c.Resolve<ILogger>())).AsWebApiActionFilterWhere(descriptor => true, FilterScope.Global));

        Assert.Equal("filterScope", exception.ParamName);
    }

    [Fact]
    public void AsWebApiActionFilterWhere_NonFilterService()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentException>(
            () => builder.RegisterInstance(new object()).AsWebApiActionFilterWhere(descriptor => true));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsWebApiActionFilterWhere_NullPredicate()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestActionFilter(c.Resolve<ILogger>())).AsWebApiActionFilterWhere((Func<ILifetimeScope, HttpActionDescriptor, bool>)null));
        Assert.Equal("predicate", exception.ParamName);
    }

    [Fact]
    public void AsWebApiAuthenticationFilterFor_NonFilterService()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentException>(
            () => builder.RegisterInstance(new object()).AsWebApiAuthenticationFilterFor<TestController>());

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsWebApiAuthenticationFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestAuthenticationFilter(c.Resolve<ILogger>())).AsWebApiAuthenticationFilterFor<TestController>(null));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void AsWebApiAuthenticationFilterWhere_NullPredicate()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestActionFilter(c.Resolve<ILogger>()))
                         .AsWebApiAuthenticationFilterWhere((Func<ILifetimeScope, HttpActionDescriptor, bool>)null));
        Assert.Equal("predicate", exception.ParamName);
    }

    [Fact]
    public void AsWebApiAuthorizationFilterFor_NonFilterService()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentException>(
            () => builder.RegisterInstance(new object()).AsWebApiAuthorizationFilterFor<TestController>());

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsWebApiAuthorizationFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestAuthorizationFilter(c.Resolve<ILogger>())).AsWebApiAuthorizationFilterFor<TestController>(null));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void AsWebApiAuthorizationFilterWhere_NullPredicate()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestActionFilter(c.Resolve<ILogger>()))
                         .AsWebApiAuthorizationFilterWhere((Func<ILifetimeScope, HttpActionDescriptor, bool>)null));
        Assert.Equal("predicate", exception.ParamName);
    }

    [Fact]
    public void AsWebApiExceptionFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestExceptionFilter(c.Resolve<ILogger>())).AsWebApiExceptionFilterFor<TestController>(null));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void AsWebApiExceptionFilterWhere_NullPredicate()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestActionFilter(c.Resolve<ILogger>()))
                         .AsWebApiExceptionFilterWhere((Func<ILifetimeScope, HttpActionDescriptor, bool>)null));
        Assert.Equal("predicate", exception.ParamName);
    }

    [Fact]
    public void InstancePerApiControllerType_ControllerType()
    {
        var controllerType = typeof(TestController);
        var serviceKey = new ControllerTypeKey(controllerType);

        var builder = new ContainerBuilder();
        builder.RegisterType<object>().InstancePerApiControllerType(controllerType);
        var container = builder.Build();

        Assert.True(container.IsRegisteredWithKey<object>(serviceKey));
    }

    [Fact]
    public void InstancePerApiControllerType_NullControllerType()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.RegisterType<object>().InstancePerApiControllerType(null));

        Assert.Equal("controllerType", exception.ParamName);
    }

    [Fact]
    public void OverrideWebApiActionFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.OverrideWebApiActionFilterFor<TestController>(null));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void OverrideWebApiAuthenticationFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.OverrideWebApiAuthenticationFilterFor<TestController>(null));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void OverrideWebApiAuthorizationFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.OverrideWebApiAuthorizationFilterFor<TestController>(null));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void OverrideWebApiExceptionFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.OverrideWebApiExceptionFilterFor<TestController>(null));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void RegisterHttpRequestMessage_CalledTwice()
    {
        using var config = new HttpConfiguration();
        var builder = new ContainerBuilder();

        builder.RegisterHttpRequestMessage(config);
        builder.RegisterHttpRequestMessage(config);

        Assert.Single(config.MessageHandlers.OfType<CurrentRequestHandler>());
    }

    [Fact]
    public void RegisterHttpRequestMessage_Configuration()
    {
        using var config = new HttpConfiguration();
        var builder = new ContainerBuilder();
        builder.RegisterHttpRequestMessage(config);

        Assert.Single(config.MessageHandlers.OfType<CurrentRequestHandler>());
    }

    [Fact]
    public void RegisterHttpRequestMessage_NullConfig()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentNullException>(() => builder.RegisterHttpRequestMessage(null));

        Assert.Equal("config", exception.ParamName);
    }

    [Fact]
    public void RegisterWebApiModelBinderProvider_NullBuilder()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => Autofac.Integration.WebApi.RegistrationExtensions.RegisterWebApiModelBinderProvider(null));
        Assert.Equal("builder", exception.ParamName);
    }
}
