using System;
using NUnit.Framework;
using Smartstore.Test.Common.Stubs;

namespace Smartstore.Tests;

[TestFixture]
public class SingletonTests
{
    private const string IgnoreReason = "Restored in milestone 2: legacy Singleton<T>/SingletonList<T>/SingletonDictionary infrastructure (port or formally drop in favor of DI)";

    [Test]
    [Ignore(IgnoreReason)]
    public void Singleton_IsNullByDefault()
    {
        var instance = StubSingleton<SingletonTests>.Instance;
        Assert.That(instance, Is.Null);
    }

    [Test]
    [Ignore(IgnoreReason)]
    public void Singletons_ShareSame_SingletonsDictionary()
    {
        StubSingleton<object>.Instance = 1;
        StubSingleton<object>.Instance = 2.0;

        Assert.That(StubSingleton<object>.AllSingletons, Is.SameAs(StubSingleton<SingletonTests>.AllSingletons));
        Assert.That(StubSingleton<object>.AllSingletons[typeof(int)], Is.EqualTo(1));
        Assert.That(StubSingleton<object>.AllSingletons[typeof(double)], Is.EqualTo(2.0));
    }

    [Test]
    [Ignore(IgnoreReason)]
    public void SingletonDictionary_IsCreatedByDefault()
    {
        var instance = StubSingletonDictionary<SingletonTests, object>.Instance;
        Assert.That(instance, Is.Not.Null);
    }

    [Test]
    [Ignore(IgnoreReason)]
    public void SingletonDictionary_CanStoreStuff()
    {
        var instance = StubSingletonDictionary<Type, SingletonTests>.Instance;
        instance[typeof(SingletonTests)] = this;
        Assert.That(instance[typeof(SingletonTests)], Is.SameAs(this));
    }

    [Test]
    [Ignore(IgnoreReason)]
    public void SingletonList_IsCreatedByDefault()
    {
        var instance = StubSingletonList<SingletonTests>.Instance;
        Assert.That(instance, Is.Not.Null);
    }

    [Test]
    [Ignore(IgnoreReason)]
    public void SingletonList_CanStoreItems()
    {
        var instance = StubSingletonList<SingletonTests>.Instance;
        instance.Insert(0, this);
        Assert.That(instance[0], Is.SameAs(this));
    }
}
