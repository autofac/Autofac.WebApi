// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Reflection;
using System.Web.Http;
using System.Web.Http.ModelBinding;
using Autofac.Integration.WebApi.Specification.Test.TestTypes;

namespace Autofac.Integration.WebApi.Specification.Test;

public class WebApiRegistrationTests
{
    [Fact]
    public void RegisterApiControllersRegistersTypesWithControllerSuffix()
    {
        var builder = new ContainerBuilder();

        builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

        var container = builder.Build();
        Assert.True(container.IsRegistered<TestController>());
    }

    [Fact]
    public void RegisterApiControllersIgnoresTypesWithoutControllerSuffixByDefault()
    {
        var builder = new ContainerBuilder();

        builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

        var container = builder.Build();
        Assert.False(container.IsRegistered<IsAControllerNot>());
    }

    [Fact]
    public void RegisterApiControllersAllowsCustomSuffixToSpecified()
    {
        var builder = new ContainerBuilder();

        builder.RegisterApiControllers("WithSuffix", Assembly.GetExecutingAssembly());

        var container = builder.Build();
        Assert.True(container.IsRegistered<TestControllerWithSuffix>());
    }

    [Fact]
    public void RegisterApiControllersFindsTypesImplementingInterfaceOnly()
    {
        var builder = new ContainerBuilder();

        builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

        var container = builder.Build();
        Assert.True(container.IsRegistered<InterfaceController>());
    }

    [Fact]
    public void RegisterWebApiModelBinderProviderRegistersSingleInstanceProvider()
    {
        var builder = new ContainerBuilder();
        builder.RegisterWebApiModelBinderProvider();
        using var config = new HttpConfiguration();
        builder.RegisterInstance(config);
        var container = builder.Build();

        var resolvedProvider1 = container.Resolve<ModelBinderProvider>();
        var resolvedProvider2 = container.Resolve<ModelBinderProvider>();

        Assert.Same(resolvedProvider2, resolvedProvider1);
    }

    [Fact]
    public void AsModelBinderForTypesRegistersInstanceModelBinder()
    {
        var builder = new ContainerBuilder();
        var binder = new TestModelBinder(new Dependency());
        builder.RegisterInstance(binder).AsModelBinderForTypes(typeof(TestModel1));
        var container = builder.Build();
        var resolver = new AutofacWebApiDependencyResolver(container);
        using var configuration = new HttpConfiguration { DependencyResolver = resolver };
        var provider = new AutofacWebApiModelBinderProvider();
        Assert.Same(binder, provider.GetBinder(configuration, typeof(TestModel1)));
    }

    [Fact]
    public void AsModelBinderForTypesRegistersTypeModelBinder()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<Dependency>();
        builder.RegisterType<TestModelBinder>().AsModelBinderForTypes(typeof(TestModel1), typeof(TestModel2));
        var container = builder.Build();
        var resolver = new AutofacWebApiDependencyResolver(container);
        using var configuration = new HttpConfiguration { DependencyResolver = resolver };
        var provider = new AutofacWebApiModelBinderProvider();

        Assert.IsType<TestModelBinder>(provider.GetBinder(configuration, typeof(TestModel1)));
        Assert.IsType<TestModelBinder>(provider.GetBinder(configuration, typeof(TestModel2)));
    }

    [Fact]
    public void CanRegisterMultipleFilterTypesAgainstSingleService()
    {
        var builder = new ContainerBuilder();
        builder.RegisterInstance(new TestCombinationFilter())
            .AsWebApiActionFilterFor<TestController>()
            .AsWebApiAuthenticationFilterFor<TestController>()
            .AsWebApiAuthorizationFilterFor<TestController>()
            .AsWebApiExceptionFilterFor<TestController>();

        using var configuration = new HttpConfiguration();
        builder.RegisterWebApiFilterProvider(configuration);
        var container = builder.Build();

        Assert.NotNull(container.Resolve<IAutofacContinuationActionFilter>());
        Assert.NotNull(container.Resolve<IAutofacAuthenticationFilter>());
        Assert.NotNull(container.Resolve<IAutofacAuthorizationFilter>());
        Assert.NotNull(container.Resolve<IAutofacExceptionFilter>());
    }

    [Fact]
    public void AutofacActionFilterIsAdapted()
    {
        var builder = new ContainerBuilder();
        builder.RegisterInstance(new TestCombinationFilter())
            .AsWebApiActionFilterFor<TestController>();

        using var configuration = new HttpConfiguration();

        builder.RegisterWebApiFilterProvider(configuration);

        var container = builder.Build();

        Assert.NotNull(container.Resolve<IAutofacContinuationActionFilter>());
    }
}
