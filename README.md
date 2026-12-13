<h1 align="center">
  <br>
  Reflectify
  <br>
</h1>

<h4 align="center">Reflection extensions without causing dependency pains</h4>

<div align="center">

[![](https://img.shields.io/github/actions/workflow/status/dennisdoomen/reflectify/build.yml?branch=main)](https://github.com/dennisdoomen/reflectify/actions?query=branch%3amain)
[![Coverage report](https://img.shields.io/badge/coverage-octocov-blue)](https://octocov.dev/dennisdoomen/reflectify)
[![](https://img.shields.io/github/release/DennisDoomen/Reflectify.svg?label=latest%20release&color=007edf)](https://github.com/dennisdoomen/reflectify/releases/latest)
[![](https://img.shields.io/nuget/dt/Reflectify.svg?label=downloads&color=007edf&logo=nuget)](https://www.nuget.org/packages/Reflectify)
[![](https://img.shields.io/librariesio/dependents/nuget/Reflectify.svg?label=dependent%20libraries)](https://libraries.io/nuget/Reflectify)
![GitHub Repo stars](https://img.shields.io/github/stars/dennisdoomen/reflectify?style=flat)
[![GitHub contributors](https://img.shields.io/github/contributors/dennisdoomen/reflectify)](https://github.com/dennisdoomen/reflectify/graphs/contributors)
[![GitHub last commit](https://img.shields.io/github/last-commit/dennisdoomen/reflectify)](https://github.com/dennisdoomen/reflectify)
[![GitHub commit activity](https://img.shields.io/github/commit-activity/m/dennisdoomen/reflectify)](https://github.com/dennisdoomen/reflectify/graphs/commit-activity)
[![open issues](https://img.shields.io/github/issues/dennisdoomen/reflectify)](https://github.com/dennisdoomen/reflectify/issues)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg?style=flat-square)](https://makeapullrequest.com)
![](https://img.shields.io/badge/release%20strategy-githubflow-orange.svg)
![Static Badge](https://img.shields.io/badge/4.7%2C_8.0-dummy?label=dotnet&color=%235027d5)



<a href="#about">About</a> •
<a href="#how-to-use-it">How To Use</a> •
<a href="#download">Download</a> •
<a href="#contributors">Contributors</a> •
<a href="#versioning">Versioning</a> •
<a href="#credits">Credits</a> •
<a href="#related">Related</a> •
<a href="#license">License</a>

</div>

## About

### What's this?

Reflectify offers a bunch of extension methods to provide information such as the properties or fields a type exposes
and metadata about those members, and many other details about classes, records and interfaces. It supports all major
.NET versions and even understands explicitly implemented properties or properties coming from default interface
implementations, a C# 8 feature.

### What's so special about that?

Nothing really, but it offers that functionality through a content-only NuGet package that relies on C# 12. In other words, you can use this
package in your own packages, without the need to tie yourself to the Reflectify package. Oh, and it's used
by [an open-source project](https://fluentassertions.com/) with over 400 million downloads.

### Who created this?
My name is Dennis Doomen and I'm a Microsoft MVP and Principal Consultant at [Aviva Solutions](https://avivasolutions.nl/) with 28 years of experience under my belt. As a software architect and/or lead developer, I specialize in designing full-stack enterprise solutions based on .NET as well as providing coaching on all aspects of designing, building, deploying and maintaining software systems. I'm the author of [Fluent Assertions](https://www.fluentassertions.com), a popular .NET assertion library, [Liquid Projections](https://www.liquidprojections.net), a set of libraries for building Event Sourcing projections and I've been maintaining [coding guidelines for C#](https://www.csharpcodingguidelines.com) since 2001.

Contact me through [Email](mailto:dennis.doomen@avivasolutions.nl), [BlueSky](https://bsky.app/profile/ddoomen.bsky.social), [Twitter/X](https://twitter.com/ddoomen) or [Mastadon](https://mastodon.social/@ddoomen)

## How do I use it?

Simple, to get the properties of a type, add the `Reflectify` NuGet package to a project that targets at least C# 12 and use

```csharp
using Reflectify;

var properties = typeof(SuperClass).GetProperties(
    MemberKind.Public | MemberKind.ExplicitlyImplemented | MemberKind.DefaultInterfaceProperties);
```

You can take any of the options `Public`, `Internal`, `Protected`, `Private`, `Static`, `ExplictlyImplemented` and `DefaultInterfaceProperties`.

If you need the fields, use `GetFields` (which obviously cannot be explicitly implemented, nor be part of interfaces),
and if you need the members, use `GetMembers`. You can also request individual members by name, like
`GetProperty("Name", MemberKind.Public)` or `GetField("Name", MemberKind.Internal)`.

To get more metadata from a `PropertyInfo`, you can use extensions methods like:

* `GetSerializedName` to read the name specified by System.Text.Json's `JsonPropertyName` attribute, or the CLR name if none is set.
* `IsExplictlyImplemented`
* `IsIndexer`
* `HasAttribute` and `HasAttributeInHierarchy`, with an optional predicate to filter on attribute properties.
* `GetAttribute` and `GetMatchingAttributes` to retrieve the (single) attribute(s) a member is decorated with,
  with an optional predicate to filter on attribute properties. These do not consider the member's inheritance
  hierarchy; use `HasAttributeInHierarchy` if you need to know whether the attribute is present anywhere in it.
* `IsPublic`, `IsInternal`, `IsProtected`, `IsPrivate`, `IsAbstract`, `IsVirtual`, `IsStatic` and `IsOverride` to check
  whether either the getter or setter matches the criteria
* `IsInitOnly` to detect C# 9 init-only properties, `IsRequired` to detect the C# 11 `required` modifier,
  and `IsWritable` to see if a property can be assigned outside of an object initializer or constructor
* `IsAutoProperty` to recognize C# auto-properties, and `GetBackingField` to find the compiler-generated storage
  for auto-properties and C# 14 properties that use `field`. `GetBackingField` returns `null` if no field is recognized.
* `GetNullability` and `IsNullableReference` to determine the nullable reference type annotation of the property

Similarly, you can find indexers using `FindIndexers`, conversion operators through `FindImplicitConversionOperators`
and `FindExplicitConversionOperators`, and methods via `FindMethod`, `FindParameterlessMethod` and `HasMethod`.
You can also enumerate all the methods of a type hierarchy with `GetMethods`, using the same `MemberKind` options as
`GetProperties`. It skips property/event accessors, indexers and operators by default, and de-duplicates overridden
or `new`-hidden methods so only the most derived one is returned.

For a `MethodInfo`, use `IsAsync` to detect async state machine metadata, not merely a task return type. Use
`IsIterator` to detect synchronous and asynchronous iterators, `IsExtensionMethod` to detect extension methods,
and `IsOverride` to detect methods whose base definition is declared on a different type.

Events follow the same visibility and hierarchy rules as properties, so use `GetEvents` and `FindEvent` the same way
you would use `GetProperties` and `FindProperty`. To get metadata from an `EventInfo`, use `IsExplicitlyImplemented`,
or check either the add or remove accessor with `IsPublic`, `IsInternal`, `IsProtected`, `IsPrivate`, `IsAbstract`,
`IsVirtual`, `IsStatic` or `IsOverride`.

For properties and events, `IsVirtual` reports the CLR virtual flag, not whether a derived type can override the
member. It can be true for sealed overrides and interface implementations whose accessors are marked virtual.

Constructors are not inherited, so `GetConstructors` and `FindConstructor` only look at the constructors declared
directly on the type you ask for, using the same `MemberKind` visibility flags. Omitting the parameter types on
`FindConstructor` means the parameterless constructor, just like `Type.GetConstructor(Type.EmptyTypes)` does.
`HasDefaultConstructor` tells you whether the type has a public parameterless constructor (or is a value type, which
always has one), the kind of constructor `Activator.CreateInstance(Type)` requires.

For a `FieldInfo`, you can use `GetNullability` and `IsNullableReference` in the same way as for `PropertyInfo`.
Use `IsBackingField` to identify C# compiler-generated property storage and `GetBackedProperty` to find the
corresponding property, or `null` if none is recognized. These helpers do not guess backing fields for other compiler conventions.

For `ParameterInfo`, you can use:

* `HasAttribute` and `HasAttributeInHierarchy` to check whether a parameter is decorated with a specific attribute, with an optional predicate to filter on attribute properties.
* `GetAttribute` and `GetMatchingAttributes` to retrieve the (single) attribute(s) a parameter is decorated with,
  with an optional predicate to filter on attribute properties.
* `GetNullability` and `IsNullableReference` to determine the nullable reference type annotation of the parameter.
* `IsParams` to recognize `params` arrays and collections, `IsReadOnlyRef` to recognize `in` and `ref readonly`
  parameters, and `IsScoped` to detect the `scoped` metadata annotation.
* `TryGetDefaultValue` to read declared defaults, including `decimal` and `DateTime` constants. Its return value
  distinguishes a declared `null` default from a missing default.

Other extension methods act on `Type` directly and include:

* `IsDerivedFromOpenGeneric` and `GetClosedGenericInterfaces`
* `TryGetGenericArguments` to get the arguments for an open generic definition from the type itself, a base class,
  or an implemented or inherited interface. If multiple interfaces match, it uses the first one returned by reflection.
* Various `HasAttribute`, `HasAttributeInHierarchy`, `GetAttribute` and `GetMatchingAttributes` overloads, with and
  without additional filtering.
* `IsObsolete` to detect obsolete types and members, including members declared on obsolete types.
* `OverridesEquals` to determine if a type implements value semantics
* `IsSameOrInherits` to see if a type is the same as or derives from another (open-generic) type
* `IsCompilerGenerated` and `HasFriendlyName` to see if a type is (partially) generated by the compiler, like records,
  tuples, etc.
* `IsAnonymous`, `IsTuple`, `IsRecord`, `IsRecordClass`, `IsRecordStruct`, `IsKeyValuePair`, `IsDelegate`, `IsStruct`, `IsRefStruct` to find these types.
* `IsPositionalRecord` and `GetPrimaryConstructor` identify positional records and their constructors using the
  compiler-generated `Deconstruct` signature. Empty positional parameter lists, records that replace the generated
  `Deconstruct`, and non-record primary constructors are not recognized.
* `GetMatchingProperty` maps a positional constructor parameter to its matching declared property with a generated getter.
  `IsRecordInfrastructure` lets callers filter out synthesized `EqualityContract` properties without changing enumeration.
* `IsReadOnlyStruct` to detect readonly structs, and `IsFileLocal` to detect C# 11 `file`-local types.
* `IsStaticClass`, `IsFlagsEnum`, and `IsInlineArray` to detect static classes, `[Flags]` enums, and C# 12 inline arrays.
* `IsExtensionBlock` to detect compiler-generated grouping and marker types for C# 14 extension blocks.
* `GetNonGenericName` to get the name of a type without the generic backtick and number of parameters.
* `GetFriendlyName` and `GetFullFriendlyName` to render a type the way a C# developer would write it, e.g.
  `Dictionary<string, List<int>>` or `int?`, optionally including the full namespace.
* `IsNullable` to check whether a type is a constructed `Nullable<T>`.
* `IsEnumerable` and `GetElementTypeOfEnumerable` to check whether a type is an enumerable (excluding `string`) and, if so, get its element type.
* `IsDictionary` and `TryGetDictionaryTypes` to check whether a type is a dictionary and, if so, get its key and value types.
* `IsSet` to detect mutable and read-only set interfaces, and `IsReadOnlyCollection` to detect types with an
  `IReadOnlyCollection<T>` interface but no `ICollection<T>` interface. The latter does not inspect an instance's `IsReadOnly` value.
* `IsAwaitable` to check whether a type can be awaited using `await`, based on the compiler's awaitable pattern.
* `IsTaskLike` to check whether a type is `Task`, `Task<T>`, `ValueTask`, or `ValueTask<T>`.
* `IsNumeric` to check whether a type is one of the numeric primitive types (including `decimal`).
* `IsPrimitiveOrString` to check whether a type is a CLR primitive or `string`.

Additionally, Reflectify offers some helpers such as

* `NullableOrActualType` to get the actual type of a nullable type or the type itself if it's not nullable.
* `GetDefaultValue` to get what `default(T)` would return for a `Type`, e.g. `0` for `int` and `null` for `string` or `int?`.
  It does not run struct constructors and throws `ArgumentException` for open generic types, `void`, pointers, byrefs, and ref structs.
* `GetConstants<T>` to get the values of the public `const` and `static readonly` fields of type `T`, including those
  of base classes. This is useful for classes that act like an enum.
* `GetMemberInfo` and `GetPropertyInfo` to get the member selected by an expression like `x => x.Name`.

`GetNullability` returns a `Nullability` enum (`Unknown`, `NotNull` or `Nullable`) that reflects the compiler-emitted
nullable reference type metadata for reference types, and treats value types consistently with `NullableOrActualType`
(e.g. `int` is `NotNull`, `int?` is `Nullable`). `IsNullableReference` is a convenience shortcut for
`GetNullability() == Nullability.Nullable`. On .NET 6 and later this is backed by `NullabilityInfoContext`; on older
targets it's determined by reading the compiler's `NullableAttribute`/`NullableContextAttribute` metadata directly.

Use `GetNullabilityDetails()` on a property, field, or parameter to inspect the full type. For example, for a
`List<string?>` property, `details.Nullability` is `NotNull` and `details.GenericTypeArguments[0].Nullability` is
`Nullable`. For `string?[]`, `details.ElementType` describes the nullable string. Both can be followed recursively
for nested types such as `Dictionary<string, List<string?[]>>`.

`GetFriendlyName` also formats reflection members for diagnostic messages: methods and constructors as signatures
(`Find<T>(int id, string? name)`), properties as `Customer.Name`, and indexers as `this[int index]`. Formatting
a parameter directly includes its passing modifier, top-level nullability and default value, for example
`ref readonly Point point`, `params int[] values`, or `string? name = null`.
Defaults without a practical C# literal, such as metadata-provided `DateTime` values, are displayed as `default`.

## Download

This library is available as [a NuGet package](https://www.nuget.org/packages/Reflectify) on https://nuget.org. To install it, use the following command-line:

  `dotnet add package Reflectify`

## Contributors

Your contributions are always welcome! Please have a look at the [contribution guidelines](CONTRIBUTING.md) first.

<a href="https://github.com/dennisdoomen/Reflectify/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=dennisdoomen/Reflectify" alt="contrib.rocks image" />
</a>

(Made with [contrib.rocks](https://contrib.rocks))

## Versioning
This library uses [Semantic Versioning](https://semver.org/) to give meaning to the version numbers. For the versions available, see the [tags](/releases) on this repository.

## Credits
This library wouldn't have been possible without the following tools, packages and companies:

* [Fallout](https://github.com/Fallout-build/Fallout) - Build automation for C# and .NET, the successor to Nuke
* [Rider](https://www.jetbrains.com/rider/) - The world's most loved .NET and game dev IDE
* [xUnit](https://xunit.net/) - Community-focused unit testing tool for .NET.
* [Coverlet](https://github.com/coverlet-coverage/coverlet) - Cross platform code coverage for .NET
* [Polysharp](https://github.com/Sergio0694/PolySharp) - Generated, source-only polyfills for C# language features
* [GitVersion](https://gitversion.net/) - From git log to SemVer in no time
* [ReportGenerator](https://reportgenerator.io/) - Powerful code coverage visualization

## Support the project
* [Github Sponsors](https://github.com/sponsors/dennisdoomen)
* [Tip Me](https://paypal.me/fluentassertions)
* [Buy me a Coffee](https://ko-fi.com/dennisdoomen)
* [Sponsor Me](https://www.patreon.com/bePatron?u=9250052&redirect_uri=http%3A%2F%2Ffluentassertions.com%2F&utm_medium=widget)

## You may also like

* [My Blog](https://www.dennisdoomen.com)
* [Mockly](https://github.com/dennisdoomen/mockly?tab=readme-ov-file#readme) - Fluent HTTP mocking for .NET like it should have been done
* [Pathy](https://github.com/dennisdoomen/pathy?tab=readme-ov-file#readme) - Fluently building and using file and directory paths without binary dependencies
* [FluentAssertions](https://github.com/fluentassertions/fluentassertions) - Extension methods to fluently assert the outcome of .NET tests
* [C# Coding Guidelines](https://csharpcodingguidelines.com/) - Forkable coding guidelines for all C# versions

## License
This project is licensed under the MIT License - see the [LICENSE.md](LICENSE.md) file for details.
