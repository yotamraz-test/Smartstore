using NUnit.Framework;
using Smartstore.ComponentModel;
using Smartstore.Core.Catalog.Products;
using Smartstore.Test.Common;
using Smartstore.Test.Common.Stubs;

namespace Smartstore.Tests.ComponentModel;

[TestFixture]
public class FastPropertyTests
{
    [Test]
    public void Can_get_fastproperty_by_name_from_cache()
    {
        var properties = FastProperty.GetProperties(typeof(Product));
        var fastProp = properties["Name"];

        fastProp.ShouldNotBeNull();
        fastProp.Property.Name.ShouldEqual("Name");

        // from cache
        var fastProp2 = FastProperty.GetProperties(typeof(Product))["Name"];
        Assert.That(fastProp2, Is.SameAs(fastProp));
        Assert.That(FastProperty.GetProperties(typeof(Product)), Is.SameAs(properties));
    }

    [Test]
    public void Can_get_fastproperty_matching_propertyinfo()
    {
        var pi = typeof(Product).GetProperty("Name");
        var fastProp = FastProperty.GetProperties(typeof(Product))["Name"];

        fastProp.ShouldNotBeNull();
        Assert.That(fastProp.Property, Is.SameAs(pi));
    }

    [Test]
    public void Can_get_and_set_value_by_fastproperty()
    {
        var fastProp = FastProperty.GetProperties(typeof(Product))["Name"];

        var product = new Product { Name = "MyName" };
        fastProp.GetValue(product).ShouldEqual("MyName");

        fastProp.SetValue(product, "Other");
        product.Name.ShouldEqual("Other");
    }

    [Test]
    [Ignore("Restored in milestone 2: FastProperty.GetProperty<T>(lambda, PropertyCachingStrategy) single-property API")]
    public void Can_create_fastproperty_by_lambda()
    {
        var fastProp = StubFastProperty.GetProperty<Product>(x => x.Name);
        fastProp.ShouldNotBeNull();
        fastProp.Property.Name.ShouldEqual("Name");

        // from cache
        var fastProp2 = StubFastProperty.GetProperty<Product>(x => x.Name);
        Assert.That(fastProp2, Is.SameAs(fastProp));
    }

    [Test]
    [Ignore("Restored in milestone 2: FastProperty.GetProperty(PropertyInfo, PropertyCachingStrategy) single-property API")]
    public void Can_create_fastproperty_by_propinfo()
    {
        var pi = typeof(Product).GetProperty("Name");

        var fastProp = StubFastProperty.GetProperty(pi);
        fastProp.ShouldNotBeNull();
        fastProp.Property.Name.ShouldEqual("Name");

        // from cache
        var fastProp2 = StubFastProperty.GetProperty<Product>(x => x.Name);
        Assert.That(fastProp2, Is.SameAs(fastProp));
        Assert.That(fastProp.Property, Is.SameAs(pi));
    }

    [Test]
    [Ignore("Restored in milestone 2: FastProperty.GetProperty(Type, string, PropertyCachingStrategy) single-property API")]
    public void Can_create_fastproperty_by_name()
    {
        var fastProp = StubFastProperty.GetProperty(typeof(Product), "Name");
        fastProp.ShouldNotBeNull();
        fastProp.Property.Name.ShouldEqual("Name");

        // from cache
        var fastProp2 = StubFastProperty.GetProperty<Product>(x => x.Name);
        Assert.That(fastProp2, Is.SameAs(fastProp));

        var product = new Product { Name = "MyName" };
        fastProp.GetValue(product).ShouldEqual("MyName");
    }
}
