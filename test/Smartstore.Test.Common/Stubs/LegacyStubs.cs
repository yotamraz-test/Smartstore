using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using Smartstore.ComponentModel;

namespace Smartstore.Test.Common.Stubs;

// Compiling stubs for APIs that exist in the legacy SmartStoreNET code base but have not been
// ported to Smartstore yet. Tests that depend on them are marked with [Ignore("Restored in milestone N: ...")].
// When the real API is ported, delete the stub and point the test's usings to the real type.

/// <summary>
/// Stub for legacy <c>SmartStore.Core.Infrastructure.Singleton&lt;T&gt;</c> (replaced by DI in Smartstore).
/// </summary>
public static class StubSingleton<T> where T : class
{
    private const string NotPortedMessage = "Singleton<T> is not ported.";

    public static T Instance
    {
        get => throw new NotImplementedException(NotPortedMessage);
        set => throw new NotImplementedException(NotPortedMessage);
    }

    public static IDictionary<Type, object> AllSingletons
        => throw new NotImplementedException(NotPortedMessage);
}

/// <summary>
/// Stub for legacy <c>SingletonList&lt;T&gt;</c>.
/// </summary>
public static class StubSingletonList<T>
{
    public static IList<T> Instance
        => throw new NotImplementedException("SingletonList<T> is not ported.");
}

/// <summary>
/// Stub for legacy <c>SingletonDictionary&lt;TKey, TValue&gt;</c>.
/// </summary>
public static class StubSingletonDictionary<TKey, TValue>
{
    public static IDictionary<TKey, TValue> Instance
        => throw new NotImplementedException("SingletonDictionary<TKey, TValue> is not ported.");
}

/// <summary>
/// Stub for legacy blog domain entity <c>SmartStore.Core.Domain.Blogs.BlogPost</c>.
/// </summary>
public class StubBlogPost
{
    public string Tags { get; set; }

    public string[] ParseTags()
        => throw new NotImplementedException("BlogPost is not ported.");
}

/// <summary>
/// Stubs for legacy extension methods that have no counterpart in Smartstore yet.
/// </summary>
public static class StubExtensions
{
    /// <summary>
    /// Legacy <c>MiscExtensions.IsNullOrDefault&lt;T&gt;(this T?)</c>.
    /// </summary>
    public static bool IsNullOrDefault<T>(this T? value) where T : struct
        => throw new NotImplementedException("IsNullOrDefault is not ported.");
}

/// <summary>
/// Stub for the legacy single-property <c>FastProperty.GetProperty</c> overloads
/// (Smartstore only exposes <see cref="FastProperty.GetProperties(Type, bool)"/>).
/// </summary>
public static class StubFastProperty
{
    public static FastProperty GetProperty<T>(Expression<Func<T, object>> propertyExpression)
        => throw new NotImplementedException("FastProperty.GetProperty(lambda) is not ported.");

    public static FastProperty GetProperty(PropertyInfo propertyInfo)
        => throw new NotImplementedException("FastProperty.GetProperty(PropertyInfo) is not ported.");

    public static FastProperty GetProperty(Type type, string propertyName)
        => throw new NotImplementedException("FastProperty.GetProperty(Type, string) is not ported.");
}
