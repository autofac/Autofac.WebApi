// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Web.Http;
using System.Web.Http.Controllers;
using Autofac.Integration.WebApi.Specification.Test.TestTypes;

namespace Autofac.Integration.WebApi.Specification.Test;

public class AutofacWebApiFilterProviderFixture
{
    [Fact]
    public void FilterRegistrationsWithoutMetadataIgnored()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<AuthorizeAttribute>().AsImplementedInterfaces();
        var container = builder.Build();
        var provider = new AutofacWebApiFilterProvider(container);
        using var configuration = new HttpConfiguration { DependencyResolver = new AutofacWebApiDependencyResolver(container) };
        var actionDescriptor = BuildActionDescriptorForGetMethod();

        var filterInfos = provider.GetFilters(configuration, actionDescriptor);

        Assert.False(filterInfos.Select(f => f.Instance).OfType<AuthorizeAttribute>().Any());
    }

    [Fact]
    public void InjectsFilterPropertiesForRegisteredDependencies()
    {
        var builder = new ContainerBuilder();
        builder.Register<ILogger>(c => new Logger()).InstancePerDependency();
        var container = builder.Build();
        var provider = new AutofacWebApiFilterProvider(container);
        using var configuration = new HttpConfiguration { DependencyResolver = new AutofacWebApiDependencyResolver(container) };
        var actionDescriptor = BuildActionDescriptorForGetMethod();

        var filterInfos = provider.GetFilters(configuration, actionDescriptor).ToArray();

        var filter = filterInfos.Select(info => info.Instance).OfType<CustomActionFilterAttribute>().Single();
        Assert.IsAssignableFrom<ILogger>(filter.Logger);
    }

    [Fact]
    public void ReturnsFiltersWithoutPropertyInjectionForUnregisteredDependencies()
    {
        var builder = new ContainerBuilder();
        var container = builder.Build();
        var provider = new AutofacWebApiFilterProvider(container);
        using var configuration = new HttpConfiguration { DependencyResolver = new AutofacWebApiDependencyResolver(container) };
        var actionDescriptor = BuildActionDescriptorForGetMethod();

        var filterInfos = provider.GetFilters(configuration, actionDescriptor).ToArray();

        var filter = filterInfos.Select(info => info.Instance).OfType<CustomActionFilterAttribute>().Single();
        Assert.Null(filter.Logger);
    }

    private static ReflectedHttpActionDescriptor BuildActionDescriptorForGetMethod()
    {
        return BuildActionDescriptorForGetMethod(typeof(TestController));
    }

    private static ReflectedHttpActionDescriptor BuildActionDescriptorForGetMethod(Type controllerType)
    {
        var controllerDescriptor = new HttpControllerDescriptor { ControllerType = controllerType };
        var methodInfo = typeof(TestController).GetMethod("Get");
        var actionDescriptor = new ReflectedHttpActionDescriptor(controllerDescriptor, methodInfo);
        return actionDescriptor;
    }
}
