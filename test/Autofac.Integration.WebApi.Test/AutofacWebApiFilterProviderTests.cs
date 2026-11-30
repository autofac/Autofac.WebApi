// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Web.Http;
using System.Web.Http.Controllers;
using Autofac.Integration.WebApi.Test.TestTypes;

namespace Autofac.Integration.WebApi.Test;

public class AutofacWebApiFilterProviderTests
{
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

    [Fact]
    public void ResolvesMultipleFiltersOfDifferentTypes()
    {
        var builder = new ContainerBuilder();
        builder.Register<ILogger>(c => new Logger()).InstancePerDependency();

        builder.Register(c => new TestAuthenticationFilter(c.Resolve<ILogger>()))
            .AsWebApiAuthenticationFilterFor<TestController>()
            .InstancePerRequest();

        builder.Register(c => new TestAuthorizationFilter(c.Resolve<ILogger>()))
            .AsWebApiAuthorizationFilterFor<TestController>()
            .InstancePerRequest();

        builder.Register(c => new TestExceptionFilter(c.Resolve<ILogger>()))
            .AsWebApiExceptionFilterFor<TestController>()
            .InstancePerRequest();

        builder.Register(c => new TestActionFilter(c.Resolve<ILogger>()))
            .AsWebApiActionFilterFor<TestController>()
            .InstancePerRequest();

        using var configuration = new HttpConfiguration();
        builder.RegisterWebApiFilterProvider(configuration);
        var container = builder.Build();
        var provider = new AutofacWebApiFilterProvider(container);
        configuration.DependencyResolver = new AutofacWebApiDependencyResolver(container);

        var actionDescriptor = BuildActionDescriptorForGetMethod();

        var filterInfos = provider.GetFilters(configuration, actionDescriptor).ToArray();
        var filters = filterInfos.Select(info => info.Instance).ToArray();

        Assert.Single(filters.OfType<AuthenticationFilterWrapper>());
        Assert.Single(filters.OfType<AuthorizationFilterWrapperAttribute>());
        Assert.Single(filters.OfType<ExceptionFilterWrapperAttribute>());
        Assert.Single(filters.OfType<ContinuationActionFilterWrapper>());
    }
}
