// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.Mef.Test;

public class RegistrationExtensionsTests
{
    [Fact]
    public void RegisterMetadataRegistrationSources_WhenContainerBuilt_AddsStronglyTypedMetaRegistrationSource()
    {
        var builder = new ContainerBuilder();
        builder.RegisterMetadataRegistrationSources();
        var container = builder.Build();

        var stronglyTypedMetaCount = container.ComponentRegistry.Sources
            .Count(source => source is StronglyTypedMetadataRegistrationSource);

        Assert.Equal(1, stronglyTypedMetaCount);
    }

    [Fact]
    public void RegisterMetadataRegistrationSources_WhenContainerBuilt_AddsLazyWithMetadataRegistrationSource()
    {
        var builder = new ContainerBuilder();
        builder.RegisterMetadataRegistrationSources();
        var container = builder.Build();

        var lazyWithMetadataCount = container.ComponentRegistry.Sources.Count(
        source => source is LazyWithMetadataRegistrationSource);

        Assert.Equal(1, lazyWithMetadataCount);
    }
}
