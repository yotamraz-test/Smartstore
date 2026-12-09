---
description: Project-level gap matrix between SmartStoreNET (legacy) and Smartstore
---

# Gap analysis: SmartStoreNET to Smartstore

This page is the authoritative, project-level list of what exists in the legacy repository (`SmartStoreNET`, .NET Framework 4.x, MVC 5, EF6) and what exists in Smartstore (net10.0, ASP.NET Core, EF Core). It drives the remaining port work. It was built by inspecting both directory trees, not by assumption.

Related pages:

* [Gap analysis: test projects](gap-analysis-tests.md) (per test file and class)
* [License compatibility](license-compatibility.md): Smartstore `LICENSE` is AGPLv3, SmartStoreNET is GPLv3; the combination is permitted (the AGPLv3 part stays AGPLv3, the GPLv3 part stays GPLv3)
* [Test stubbing convention](test-stubbing-convention.md)
* [Build and test lifecycle](build-lifecycle.md)

## Status vocabulary

| Status | Meaning |
| --- | --- |
| ported | A counterpart exists in Smartstore and covers the legacy responsibility. |
| partial | A counterpart exists, but part of the legacy scope is missing, replaced or not yet verified. |
| legacy-only | No counterpart exists in Smartstore. Either the feature was dropped, moved out of the community edition, or is still to be ported. |

Source counts are `*.cs` files (excluding `obj`/`bin`) at the time of writing. They are an indicator, not a measure of parity.

## Libraries and presentation

| SmartStoreNET project | Smartstore counterpart | Status | Evidence |
| --- | --- | --- | --- |
| `src/Libraries/SmartStore.Core` (630 cs) | `src/Smartstore` (541 cs, platform/infrastructure) and the domain half of `src/Smartstore.Core` | partial | Collections, caching, IO, ComponentModel, Events, Templating (Liquid), Search, Rules exist under `src/Smartstore/*` and `Smartstore.Core/Platform/*`. Legacy `Infrastructure/Singleton*`, `Fakes/*` (HttpContext fakes), `Plugins/*` (replaced by `Platform/Modularity`), Autofac wiring are superseded or absent. |
| `src/Libraries/SmartStore.Data` (366 cs) | `src/Smartstore.Core/Data`, `src/Smartstore.Core/Migrations`, `src/Smartstore.Data/Smartstore.Data.{SqlServer,MySql,PostgreSql,Sqlite}` | partial | EF6 `SmartObjectContext`, `Mapping/*`, SQL CE provider (`SqlCeDataProvider.cs`) and EF6 migrations are replaced by `SmartDbContext` (EF Core), FluentMigrator migrations and four provider projects. SQL CE has no counterpart (legacy-only). |
| `src/Libraries/SmartStore.Services` (583 cs) | `src/Smartstore.Core/{Catalog,Checkout,Common,Content,Platform}` | partial | Catalog, Checkout (cart, orders, payment, shipping, tax, affiliates, gift cards), Identity, Messaging, Seo, DataExchange, Scheduling, Search, Security, Localization, Media, Theming exist. Forums, Blogs, News, Polls and private messages have no counterpart (see below). |
| `src/Presentation/SmartStore.Web` (417 cs, 622 cshtml) | `src/Smartstore.Web` (417 cs, 865 cshtml) | partial | Storefront controllers exist (`Catalog`, `Checkout`, `Customer`, `Order`, `ShoppingCart`, `Search`, `Topic`, `Newsletter`, `Pdf`, `ReturnCase`, `Install`...). No `Blog`, `News`, `Boards`/Forum or `Poll` controllers. |
| `src/Presentation/SmartStore.Web/Administration` (`SmartStore.Admin`) | `src/Smartstore.Web/Areas/Admin` | partial | 63 controller files in `Areas/Admin/Controllers`. Legacy `PluginController` became `ModuleController`; online customers moved into `CustomerController.OnlineCustomers`. Legacy `BlogController`, `NewsController`, `ForumController`, `PollController` have no counterpart (legacy-only). |
| `src/Presentation/SmartStore.Web.Framework` (268 cs) | `src/Smartstore.Web.Common` (256 cs) | ported | Same layering: Bootstrapping, Controllers, Filters, Modelling, Razor, Rendering, Routing, Theming, TagHelpers, Bundling, Sass, Api (OData).  |
| `src/AssemblySharedInfo.cs`, `AssemblyVersionInfo.cs`, `*.sln`, `SmartStoreNET.proj`, `build.bat` | `src/Smartstore.Build/Smartstore.Common.props`, `Smartstore.sln`, `Smartstore.Tools.sln`, `build/` (Nuke), `build.sh/ps1/cmd` | ported | Build system replaced (MSBuild proj/bat to Nuke + SDK-style csproj). |

## Plugins to modules

All 12 legacy plugins have a counterpart in `src/Smartstore.Modules`.

| SmartStoreNET plugin | Smartstore module | Status | Evidence |
| --- | --- | --- | --- |
| `SmartStore.AmazonPay` (24 cs / 9 cshtml) | `Smartstore.AmazonPay` (25 / 6) | ported | Same layout (Controllers, Models, Services; legacy Widgets replaced by Components/Filters). Needs re-verification against current Amazon Pay API (partial for behaviour, not for structure). |
| `SmartStore.Clickatell` (8 / 1) | `Smartstore.Clickatell` (9 / 2) | ported | Same SMS provider, `Module.cs` replaces `Plugin.cs`. |
| `SmartStore.DevTools` (25 / 10) | `Smartstore.DevTools` (29 / 11) | ported | Profiler, Examples, Blocks present. |
| `SmartStore.FacebookAuth` (12 / 2) | `Smartstore.Facebook.Auth` (7 / 2) | ported | OAuth via ASP.NET Core authentication handler. |
| `SmartStore.GoogleAnalytics` (7 / 1) | `Smartstore.Google.Analytics` (13 / 2) | ported | Tracking script widget; larger in Smartstore. |
| `SmartStore.GoogleMerchantCenter` (27 / 3) | `Smartstore.Google.MerchantCenter` (14 / 10) | partial | `Providers/GmcXmlExportProvider.cs`, `Domain/GoogleProduct.cs` and migrations exist. Legacy `Services/GoogleFeedService` + `IGoogleFeedService` have no `Services/` folder in Smartstore (only `Extensions/SmartDbContextExtensions.cs`), so feature parity must be verified. |
| `SmartStore.OfflinePayment` (16 / 6) | `Smartstore.OfflinePayment` (16 / 6) | ported | Identical file counts. |
| `SmartStore.PayPal` (42 / 19) | `Smartstore.PayPal` (83 / 14) | partial | `Providers/PayPalStandardProvider.cs` exists; legacy `PayPalDirectProvider`, `PayPalExpressProvider`, `PayPalPlusProvider`, `PayPalInstalmentsProvider` and the SOAP `Web References` are replaced by PayPal Commerce (`Client/`, `Components/`, APM providers such as Sepa, Ideal, PayLater, GooglePay). The classic providers are legacy-only. |
| `SmartStore.Shipping` (20 / 2) | `Smartstore.Shipping` (15 / 7) | ported | Fixed-rate and other shipping providers. |
| `SmartStore.ShippingByWeight` (20 / 1) | `Smartstore.ShippingByWeight` (12 / 5) | ported | Provider + admin UI. |
| `SmartStore.Tax` (20 / 2) | `Smartstore.Tax` (12 / 5) | ported | Fixed-rate and by-region providers. |
| `SmartStore.WebApi` (90 / 1) | `Smartstore.WebApi` (109 / 5) | partial | Legacy OData v3 (Web API 2) is replaced by `Smartstore.Web.Common/Api` (OData on ASP.NET Core). Legacy `Controllers/OData` and `Security/WebApiPermissionProvider.cs` map to `Controllers`, `Permissions.cs` and `Services`; see `framework/web-api/breaking-changes-in-web-api-5.md`. The legacy `WebApiTests` are not ported. |

Modules that exist only in Smartstore (no legacy plugin): `Apple.Auth`, `Google.Auth`, `Microsoft.Auth`, `Twitter.Auth`, `Stripe`.

## Tools

| SmartStoreNET tool | Smartstore counterpart | Status | Evidence |
| --- | --- | --- | --- |
| `src/Tools/SmartStore.Packager` (WinForms, 9 cs) | `tools/Smartstore.Packager` (WinForms, net10.0-windows) + `tools/Smartstore.Packager.Cli` + `tools/Smartstore.Packager.Common` | ported | `PackageCreator.cs` moved to `Packager.Common`; a CLI front end and `Packager.Tests` are new. |
| `src/Tools/SmartStore.WebApi.Client` (WinForms, 16 cs) | `tools/Smartstore.WebApi.Client` | ported | `Extensions`, `HttpClient`, `Models`, `Utilities` replace `Misc`/`WebApi`. |
| `src/Tools/SmartStore.WebApi.Client.JavaScript` | `tools/Smartstore.WebApi.Client.JavaScript` | ported | Same static files (`index.html`, `smwapi-client.js`, `smwapi-consumer.js`). The legacy `CryptoJs` folder is not present in the Smartstore copy. |
| `src/Tools/SmartStore.VS.Extensions` (`.vsix` binary) | none | legacy-only | Binary Visual Studio template extension; no counterpart in `tools/`. |
| none | `tools/ThemePreviews` | new in Smartstore | `README.md`, `render.ps1`. |

## Test projects

Detailed per-file matrices are in [Gap analysis: test projects](gap-analysis-tests.md).

| SmartStoreNET test project | Smartstore counterpart | Status |
| --- | --- | --- |
| `SmartStore.Core.Tests` (29 cs) | `test/Smartstore.Tests` (35 cs) | partial: 2 of 29 files have no counterpart (`SettingTestFixture`, `WebHelperTests`); 4 more exist as ignored stubs (see test gap page) |
| `SmartStore.Tests` (shared helpers, 9 cs) | `test/Smartstore.Test.Common` (5 cs) | partial: 4 helpers superseded, 5 ported |
| `SmartStore.Services.Tests` (44 cs) | `test/Smartstore.Core.Tests` (68 cs) | partial: about half ported, rest to port or adapt |
| `SmartStore.Web.MVC.Tests` (31 cs) | `test/Smartstore.Web.Tests` (17 cs) | partial: only `FormValueRequired` ported |
| `SmartStore.Data.Tests` (82 cs, EF6 persistence tests) | `test/Smartstore.Core.Tests/Data/DataProviderTests.cs` | legacy-only (database-backed persistence tests not ported) |
| none | `tools/Smartstore.Packager.Tests` (4 cs) | new in Smartstore |

## Legacy-only features (no counterpart in Smartstore)

Verified by searching `src/` for entity classes, controllers and folders.

1. Forums: `ForumGroup`, `Forum`, `ForumTopic`, `ForumPost`, `ForumSubscription`, admin `ForumController`, storefront boards.
2. Private messages (`PrivateMessage`).
3. Blogs: `BlogPost` domain, admin `BlogController`, storefront blog. Only `PostListLayout/PostListColumns/PostIntroVisibility` enums remain in `Smartstore.Core/Content/Posts` and `JsonLdBuilder` still mentions blog posts.
4. News: `NewsItem`, admin `NewsController`, home page news items.
5. Polls: `Poll`, `PollAnswer`, admin `PollController`.
6. SQL Server Compact (`SqlCeDataProvider`).
7. Legacy classic PayPal providers (Direct, Express, Plus, Instalments) and the SOAP `Web References`.
8. `SmartStore.VS.Extensions` Visual Studio extension.
9. Legacy `Singleton<T>`/`SingletonDictionary<,>`/`SingletonList<>` helpers and `FakeHttpContext`-style fakes (superseded by DI and ASP.NET Core test primitives; no direct counterpart). The ignored `SingletonTests` are a candidate to drop.

Features that exist in Smartstore but whose legacy tests are missing (port candidates for milestones 2 to 5) are listed in the test gap page.

## Uncovered work and open points

* Parity of `Google.MerchantCenter`, `PayPal` and `WebApi` behaviour must be verified per feature, not by file count.
* Persistence tests (`SmartStore.Data.Tests`, 129 test methods) need an EF Core design (SQLite/InMemory) before they can be ported.
* Web MVC validator tests (about 120 tests) depend on whether FluentValidation validators for the same models exist in `Smartstore.Web`; to be decided per validator.
