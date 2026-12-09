---
description: How to keep the solution compiling while unported dependencies are missing
---

# Test stubbing convention

Every milestone must leave the solution building and the tests green. When a ported test depends on production code that does not exist yet in Smartstore, use the convention below. It applies to all milestones.

## Rules

1. Put stub interfaces and minimal fakes for the missing dependency in `test/Smartstore.Test.Common/Stubs` (namespace `Smartstore.Test.Common.Stubs`; consumers add the matching `using`). The stub compiles against the current code base and carries a short XML comment naming the legacy type it replaces.
2. Keep the legacy test, ported to NUnit 4 and the Smartstore namespaces, in the matching `test/Smartstore.*Tests` project and mark it with the milestone that restores the real dependency:

   ```csharp
   [Test]
   [Ignore("Restored in milestone 5: needs the ported Blog feature")]
   public void Can_parse_tags()
   {
       // original assertions stay intact
   }
   ```

3. The ignore text always starts with `Restored in milestone N:` followed by the reason. `N` is the number of the milestone that restores the dependency, so that a search for `Restored in milestone` yields the work list for that milestone. Numbers follow the milestone plan: 2 Services/Data tests, 3 Web tests, 4 Tools/VS extension, 5 plugin/feature parity audit.
4. The restoring milestone replaces the stub with the real dependency, deletes the `[Ignore]` attribute and keeps the assertions unchanged.

## Forbidden

* No conditional compilation symbols (`#if`, `DefineConstants`) to hide tests.
* No `Compile Remove` or other csproj exclusions of test files.
* No commented-out tests (the legacy `_WebHelperTests.cs` is an existing violation and is on the [port backlog](gap-analysis-tests.md)).
* No weakening of assertions to make a port pass. If EF6 versus EF Core or MVC5 versus ASP.NET Core behaviour differs, adapt the test setup, not the expected values.

## Listing ignored tests

```bash
grep -rn "Restored in milestone" test tools --include=*.cs
```

Ignored tests are reported by NUnit as skipped, so they show up in the test summary (see [build lifecycle](build-lifecycle.md)). The foundation baseline already contains two skipped tests (one test project reports "104 (2 skipped)"); they are not part of this convention.

## Current stubs

`test/Smartstore.Test.Common/Stubs/LegacyStubs.cs` holds the stubs for `Singleton<T>`, `SingletonList<T>`, `SingletonDictionary`, `BlogPost`, `IsNullOrDefault` and the single-property `FastProperty.GetProperty` overloads. `Singleton<T>` and its siblings are replaced by dependency injection in Smartstore; their ignored tests (`SingletonTests`) are a candidate to drop rather than restore.
