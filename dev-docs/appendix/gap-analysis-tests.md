---
description: Per-file gap matrix of the five legacy NUnit projects versus the Smartstore test projects
---

# Gap analysis: test projects

This page compares every test file of the five SmartStoreNET NUnit projects (`SmartStoreNET/src/Tests/*`) with the Smartstore test projects (`test/*`, `tools/Smartstore.Packager.Tests`). It complements the [project-level matrix](gap-analysis.md).

Method: files and class names were compared by directory listing, then test method names were compared for every ambiguous pair. "Tests" is the number of `[Test]`/`[TestCase]` attributes in the legacy file (an approximation; theory data is not expanded). The snapshot is the repository state of the foundation milestone; tests added by later milestones are tracked in their own milestone notes.

Status values: ported, partial, legacy-only (see [status vocabulary](gap-analysis.md#status-vocabulary)). In the "Disposition" column:

* **port**: production code exists in Smartstore, the test is simply missing. Port it.
* **adapt**: the test needs a redesign (EF6 to EF Core, MVC5 to ASP.NET Core, Autofac to the built-in container).
* **drop**: the feature itself is gone; no test is needed unless the feature returns.
* **stub**: depends on a not-yet-ported dependency (the test exists but is ignored); add a stub plus an `[Ignore("Restored in milestone N: ...")]` test per the [stubbing convention](test-stubbing-convention.md).

## SmartStore.Core.Tests to Smartstore.Tests

| Legacy file (tests) | Smartstore counterpart | Status | Disposition / evidence |
| --- | --- | --- | --- |
| `Collections/TreeNodeTests.cs` (1: `Can_Deserialize_TreeNode`) | `Json/TreeNodeJsonConverterTests.cs` (14 tests, `Can_deserialize_*`) | ported | already covered by existing Smartstore tests; nothing to port |
| `ConversionTests.cs` (8) | `ComponentModel/ConversionTests.cs` (8) | ported | same count |
| `Data/Hooks/DefaultDbHookHandlerTests.cs` (2), `FakeHooks.cs`, `HookedEntityMock.cs` | `Data/Hooks/*` | ported | same three files |
| `Domain/Blogs/BlogPostTests.cs` (1: `Can_parse_tags`) | `Domain/BlogPostTests.cs` (1, ignored) | stub | `StubBlogPost` in `Test.Common/Stubs/LegacyStubs.cs`; `[Ignore("Restored in milestone 5: ...")]`. No `BlogPost` entity in Smartstore; the milestone 5 feature parity audit decides between port and drop |
| `Domain/Common/AddressTests.cs` (1) | `Domain/AddressTests.cs` (1) | ported | |
| `Domain/Configuration/SettingTestFixture.cs` (1: `Can_create_setting`) | `Platform/Configuration/SettingTests.cs` | ported | adapted to the `Setting` entity (no name/value constructor; object initializer) |
| `Domain/Customers/CustomerTests.cs` (5) | `Domain/CustomerTests.cs` (5) | ported | |
| `Domain/Directory/CurrencyTests.cs` (25 cases) | `Domain/CurrencyTests.cs` (28 cases) | ported | uses `RoundingHelper` |
| `Domain/EntityEqualityTests.cs` (8) | `Domain/EntityEqualityTests.cs` (8) | ported | |
| `Domain/Orders/GiftCardTests.cs` (2) | `Core.Tests/Checkout/GiftCards/GiftCardTests.cs` (2) | ported | async versions |
| `Domain/Orders/RecurringPaymentTests.cs` (6: next payment date by days/weeks/months/years, inactive, remaining cycles) | `Core.Tests/Checkout/Payment/RecurringPaymentTests.cs` (6) | ported | runs against `Smartstore.Core/Checkout/Payment/Domain/RecurringPayment.cs` via the payment service |
| `Domain/Stores/StoreExtensionsTests.cs` (2) | `Domain/StoreExtensionsTests.cs` (3) | ported | |
| `ExtensionsTests.cs` (2: `Can_check_IsNullOrDefault`, `Can_Strip_Html`) | `Extensions/StringExtensionsTests.cs` (`Can_Strip_Html`), `Extensions/MiscExtensionsTests.cs` (`Can_check_IsNullOrDefault`, ignored) | partial | `IsNullOrDefault` is a stub (`StubExtensions.IsNullOrDefault` in `LegacyStubs.cs`), `[Ignore("Restored in milestone 2: ...")]` until the extension is ported |
| `Fakes/FakeTypeFinder.cs` | `Engine/TypeScannerTests.cs` / `TypeScannerBase.cs` | partial | superseded by `ITypeScanner` |
| `FastPropertyTests.cs` (3: by lambda, by PropertyInfo, by name) | `ComponentModel/FastPropertyTests.cs` (6: 3 passing, 3 ignored) | partial | the three legacy tests are ported but ignored (`StubFastProperty`, `[Ignore("Restored in milestone 2: ...")]`) because Smartstore has no single-property `GetProperty` overloads; the 3 passing tests are new (cache by name, matching `PropertyInfo`, get/set) |
| `FileSystemStorageProviderTests.cs` (11) | `FileSystemStorageProviderTests.cs` (11) | ported | |
| `Infrastructure/DependencyManagement/AutofacTests.cs` (1) | `AutofacTests.cs` (1) | ported | Autofac remains the container |
| `Infrastructure/SingletonTests.cs` (6) | `SingletonTests.cs` (6, all ignored) | stub | `StubSingleton*` stubs; `[Ignore("Restored in milestone 2: ...")]`. `Singleton<T>`, `SingletonList<T>` and `SingletonDictionary` are replaced by dependency injection in Smartstore, so these tests are a candidate to drop (decide in milestone 2) |
| `Infrastructure/TypeFinderTests.cs` (1 benchmark) | `Engine/TypeScannerTests.cs` (1) | ported | |
| `MiniMapperTest.cs` (3) | `MiniMapperTest.cs` (3) | ported | |
| `PerformanceTests.cs` | `PerformanceTests.cs` | ported | |
| `Rules/Filters/FilterTests.cs` (22), `FilterTestsBase.cs` | `Core.Tests/Catalog/Rules/Filters/*` | ported | 22 tests |
| `TopologicSortTests.cs` (2) | `TopologicSortTests.cs` (2) | ported | |
| `TypeFindingBase.cs` | `TypeScannerBase.cs` | ported | |
| `WebHelperTests.cs` (9) | `_WebHelperTests.cs` | legacy-only | adapt: the Smartstore file is entirely commented out (`// TODO: (core) Move this to another test project`); needs `HttpContext`-based rewrite |
| `WildcardTests.cs` (3) | `WildcardTests.cs` (7) | ported | |

Legacy-only files for `SmartStore.Core.Tests` (no Smartstore counterpart at all): `WebHelperTests` (commented out). Present but ignored (stub, restored later): `BlogPostTests`, `SingletonTests`, the `IsNullOrDefault` test and three `FastPropertyTests` cases. Ported or already covered by existing tests: `SettingTestFixture`, `TreeNodeTests`, `ConversionTests`, `EntityEqualityTests`, `FilterTests`, `GiftCardTests`, `RecurringPaymentTests`, `AutofacTests`.

## SmartStore.Tests (shared helpers) to Smartstore.Test.Common

| Legacy file | Smartstore counterpart | Status | Evidence |
| --- | --- | --- | --- |
| `Chronometer.cs` | `Smartstore.Test.Common/Chronometer.cs` | ported | |
| `TestExtensions.cs` | `Smartstore.Test.Common/TestExtensions.cs` | ported | `ShouldEqual`, `ShouldBeNull`... |
| `TestsBase.cs` | `Smartstore.Test.Common/TestsBase.cs` | ported | |
| `MockCommonServices.cs` | `Smartstore.Core.Tests/MockCommonServices.cs` | ported | lives in Core.Tests because it needs Core types |
| `MemoryRepository.cs`, `TestDbSet.cs` | `Smartstore.Test.Common/TestDbFactory.cs` | ported (superseded) | EF Core InMemory/SQLite replaces the fake repository |
| `ExceptionAssert.cs`, `TypeAssert.cs`, `AttributeExtensions.cs` | none | legacy-only | drop: NUnit 4 `Assert.Throws`/`Assert.That` replace them (no references in `test/`) |
| none | `TestDataProvider.cs` | new in Smartstore | |

## SmartStore.Services.Tests to Smartstore.Core.Tests

| Legacy file (tests) | Smartstore counterpart (tests) | Status | Disposition / evidence |
| --- | --- | --- | --- |
| `Catalog/PriceCalculationServiceTests.cs` (11) | `Catalog/Pricing/PriceCalculationServiceTests.cs` (15) | ported | |
| `Catalog/PriceFormatterTests.cs` (4) | `Catalog/Pricing/PriceFormattingTests.cs` (4) | ported | |
| `Catalog/ProductAttributeParserAndFormatterTests.cs` (3) | `Catalog/Attributes/AttributeHashCodeTests.cs`, `ProductVariantAttributeSelectionTests.cs` | partial | parser/formatter tests replaced by selection tests; formatter output not covered |
| `Catalog/ProductExtensionTests.cs` (2) | `Catalog/Products/ProductExtensionTests.cs` (2) | ported | |
| `Catalog/TierPriceExtensionTests.cs` (1) | `Catalog/Pricing/TierPriceExtensionTests.cs` (1) | ported | |
| `Configuration/ConfigFileSettingService.cs`, `ConfigFileSettingServiceTests.cs` (4) | none | legacy-only | drop or adapt: file-based settings service is not in Smartstore |
| `Configuration/ConfigurationProviderTests.cs` (1) | none | legacy-only | adapt: `SettingFactory`/`ISettings` exist |
| `Customers/CustomerExtensionTests.cs` (5) | `Platform/Identity/CustomerExtensionTests.cs` (5) | ported | |
| `Customers/CustomerRegistrationServiceTests.cs` (4) | none | legacy-only | adapt: registration is ASP.NET Core Identity based (`Platform/Identity/Services/UserStore.cs`, `SmartSignInManager.cs`) |
| `DataExchange/CsvWriterTests.cs` (4) | `Platform/DataExchange/CsvWriterTests.cs` (4) | ported | |
| `DataExchange/DataReaderTests.cs` (4) | `Platform/DataExchange/DataReaderTests.cs` (2) | partial | two legacy cases missing |
| `DataExchange/ImportDataSegmenterTests.cs` (1) | `Platform/DataExchange/ImportDataSegmenterTests.cs` (1) | ported | |
| `DataExchange/SyncMappingServiceTests.cs` (6) | none | legacy-only | port/adapt: `SyncMapping` entity exists (`Platform/DataExchange/Domain/SyncMapping.cs`) |
| `Directory/CurrencyServiceTests.cs` (5) | `Common/CurrencyServiceTests.cs` (4) | partial | one case missing |
| `Directory/GeoCountryLookupTests.cs` (1) | `Common/GeoCountryLookupTests.cs` (1) | ported | |
| `Directory/MeasureServiceTests.cs` (2) | `Common/MeasureServiceTests.cs` (2) | ported | |
| `Directory/TestExchangeRateProvider.cs` | `Common/TestExchangeRateProvider.cs` | ported | |
| `Discounts/DiscountExtensionsTests.cs` (2) | `Catalog/Discounts/DiscountExtensionsTests.cs` (2) | ported | |
| `Discounts/DiscountServiceTests.cs` (4) | `Catalog/Discounts/DiscountServiceTests.cs` (4) | ported | |
| `Events/ConsumerRegistryTests.cs` (3), `TestConsumers.cs` | `Smartstore.Tests/Events/ConsumerRegistryTests.cs` (15) | ported | |
| `Helpers/DateTimeHelperTests.cs` (6) | `Common/DateTimeHelperTests.cs` (6) | ported | |
| `Localization/LanguageServiceTests.cs` (1) | none | legacy-only | port: language service exists in `Platform/Localization` |
| `Logging/CustomerActivityServiceTests.cs` (2) | none | legacy-only | port: `Platform/Logging/Services/ActivityLogger.cs` exists |
| `Media/Storage/TestDatabaseMediaStorageProvider.cs` | `Content/Media/Storage/TestDatabaseMediaStorageProvider.cs` | ported | |
| `Messages/NewsLetterSubscriptionServiceTests.cs` (4) | none | legacy-only | port: `Platform/Messaging/Services/NewsletterSubscriptionService.cs` exists |
| `Messages/QueuedEmailServiceTests.cs` (1) | `Platform/Messaging/QueuedEmailServiceTests.cs` (1) | ported | |
| `MockProviderManager.cs` | `MockProviderManager.cs` | ported | |
| `Orders/CheckoutAttributeExtensionsTests.cs` (1) | `Checkout/Orders/CheckoutAttributeExtensionsTests.cs` (1) | ported | |
| `Orders/CheckoutAttributeParserAndFormatterTests.cs` (1) | none | legacy-only | port: `Checkout/Attributes` exists |
| `Orders/OrderProcessingServiceTests.cs` (16) | `Checkout/Orders/OrderProcessingServiceTests.cs` (16) | ported | |
| `Orders/OrderTotalCalculationServiceTests.cs` (16) | `Checkout/Orders/OrderTotalCalculationServiceTests.cs` (26) | ported | |
| `Payments/PaymentServiceTests.cs` (3), `TestPaymentMethod.cs` | `Checkout/Payment/PaymentServiceTests.cs` (3), `TestPaymentMethod1/2.cs` | ported | |
| `Search/LinqCatalogSearchServiceTests.cs` (26) | `Catalog/Search/LinqCatalogSearchServiceTests.cs` (35) | ported | |
| `Security/EncryptionServiceTests.cs` (3) | `Platform/Security/EncryptorTests.cs` (2) | partial | service renamed to `Encryptor`; one case missing |
| `Security/PermissionServiceTests.cs` (5) | `Platform/Security/PermissionServiceTests.cs` (5) | ported | |
| `Seo/SeoExtensionsTests.cs` (6) | `Platform/Seo/SlugUtilityTests.cs` (9) | ported | |
| `ServiceTest.cs` | `ServiceTestBase.cs` | ported | |
| `Shipping/ShippingServiceTests.cs` (5), `FixedRateTestShippingRateComputationMethod.cs` | `Checkout/Shipping/*` (5) | ported | |
| `Tax/TaxServiceTests.cs` (8), `FixedRateTestTaxProvider.cs` | `Checkout/Tax/*` (8) | ported | |

## SmartStore.Web.MVC.Tests to Smartstore.Web.Tests

| Legacy file (tests) | Smartstore counterpart | Status | Disposition / evidence |
| --- | --- | --- | --- |
| `Admin/Controllers/CategoryControllerTests.cs` (0, empty fixture) | none | legacy-only | drop |
| `Events/DateTimeConsumer.cs` | none | legacy-only | drop (helper) |
| `Framework/Controllers/AdminAuthorizeAttributeTests.cs` (4) | none | legacy-only | adapt: ASP.NET Core authorization policies |
| `Framework/Controllers/FormValueRequiredTests.cs` (5) | `Common/Controllers/FormValueRequiredTests.cs` (5) | ported | |
| `Framework/Controllers/RewriteUrlAttributeTests.cs` (6) | none | legacy-only | adapt: routing/filters differ in ASP.NET Core |
| `Framework/Templating/LiquidTemplateTests.cs` (3) | none | legacy-only | port: Liquid exists in `Smartstore.Core/Platform/Templating/Liquid` |
| `Framework/WebApi/WebApiTests.cs` (8) | none | legacy-only | adapt: OData v4 on ASP.NET Core (`Smartstore.Web.Common/Api`) |
| `Public/Infrastructure/RoutesTests.cs` (14), `RoutesTestsBase.cs`, `RouteTestingExtensions.cs` | none | legacy-only | adapt: endpoint routing, no `RouteCollection` |
| `Public/Models/News/HomePageNewsItemsModelTests.cs` (1) | none | legacy-only | drop: News removed |
| `Public/Models/Polls/PollModelTests.cs` (1) | none | legacy-only | drop: Polls removed |
| `Public/Validators/BaseValidatorTests.cs`, `TestValidator.cs`, `Person.cs` | none | legacy-only | adapt (helper base) |
| `Public/Validators/Blogs/BlogPostValidatorTests.cs` (0) | none | legacy-only | drop |
| `Public/Validators/Boards/EditForumPostValidatorTests.cs` (2), `EditForumTopicValidatorTests.cs` (4) | none | legacy-only | drop: Forums removed |
| `Public/Validators/PrivateMessages/SendPrivateMessageValidatorTests.cs` (4) | none | legacy-only | drop: private messages removed |
| `Public/Validators/Catalog/ProductEmailAFriendValidatorTests.cs` (6), `ProductReviewsValidatorTests.cs` (0) | none | legacy-only | adapt (verify validator exists in `Smartstore.Web/Models/Catalog`) |
| `Public/Validators/Common/AddressValidatorTests.cs` (21), `ContactUsValidatorTests.cs` (6) | none | legacy-only | adapt |
| `Public/Validators/CreditCardValidatorTests.cs` (1) | none | legacy-only | adapt |
| `Public/Validators/Customer/ChangePasswordValidatorTests.cs` (9), `CustomerInfoValidatorTests.cs` (19), `PasswordRecoveryConfirmValidatorTests.cs` (7), `PasswordRecoveryValidatorTests.cs` (3), `RegisterValidatorTests.cs` (15) | none | legacy-only | adapt |
| `Public/Validators/Install/InstallValidatorTests.cs` (9) | none | legacy-only | adapt |
| `Public/Validators/ShoppingCart/WishlistEmailAFriendValidatorTests.cs` (6) | none | legacy-only | adapt |

New in `Smartstore.Web.Tests` with no legacy equivalent: admin dashboard, bundling (Sass, NUglify), choice models, icon kit, tag helpers, `CatalogHelperPriceTests`, `CustomerRoleControllerTests`.

## SmartStore.Data.Tests

All files are EF6 persistence round-trip tests against SQL CE/SQL Server (`PersistenceTest.cs`, `TestDbConfiguration.cs`, `GlobalSetup.cs`). Smartstore has only `Core.Tests/Data/DataProviderTests.cs` (provider behaviour), so every file below is legacy-only (adapt to EF Core with SQLite/InMemory via `TestDbFactory`).

| Folder | Files | Entities |
| --- | --- | --- |
| `Affiliates/` | 1 | Affiliate |
| `Blogs/` | 1 | BlogPost (drop: removed feature) |
| `Catalog/` | 19 | BackInStockSubscription, Category, CategoryTemplate, Manufacturer, ManufacturerTemplate, ProductAttribute, ProductCategory, ProductManufacturer, Product, ProductPicture, ProductSpecificationAttribute, ProductTag, ProductTemplate, ProductVariantAttributeCombination, ProductVariantAttribute, ProductVariantAttributeValue, SpecificationAttributeOption, SpecificationAttribute, TierPrice |
| `Common/` | 2 | Address, GenericAttribute |
| `Configuration/` | 1 | Setting |
| `Customers/` | 5 | CustomerContent, Customer, CustomerRole, ExternalAuthenticationRecord, RewardPointsHistory |
| `Directory/` | 5 | Country, Currency, MeasureDimension, MeasureWeight, StateProvince |
| `Discounts/` | 2 | Discount, DiscountUsageHistory |
| `Forums/` | 6 | ForumGroup, Forum, ForumPost, ForumSubscription, ForumTopic, PrivateMessage (drop: removed features) |
| `Localization/` | 3 | Language, LocaleStringResource, LocalizedProperty |
| `Logging/` | 2 | ActivityLog, Log |
| `Media/` | 2 | Download, Picture (adapt to `MediaFile`) |
| `Messages/` | 5 | Campaign, EmailAccount, MessageTemplate, NewsLetterSubscription, QueuedEmail |
| `News/` | 1 | News (drop: removed feature) |
| `Orders/` | 11 | CheckoutAttribute, CheckoutAttributeValue, GiftCard, GiftCardUsageHistory, OrderItem, OrderNote, Order, RecurringPaymentHistory, RecurringPayment, ReturnRequest (adapt to `ReturnRequest`/return case), ShoppingCartItem |
| `Polls/` | 1 | Poll (drop: removed feature) |
| `Security/` | 2 | AclRecord, PermissionRecord |
| `Setup/` | 1 | `MigrateBuilderTests` (EF6 migrations; drop: FluentMigrator) |
| `Shipping/` | 3 | ShipmentItem, Shipment, ShippingMethod |
| `Stores/` | 2 | StoreMapping, Store |
| `Tasks/` | 1 | ScheduleTask |
| `Tax/` | 1 | TaxCategory |
| `Topics/` | 1 | Topic |
| root | `SchemaTests.cs`, `PersistenceTest.cs`, `GlobalSetup.cs`, `TestDbConfiguration.cs` | helpers; `SchemaTests` drop (EF6 schema) |

## Smartstore.Packager.Tests

No legacy equivalent. `tools/Smartstore.Packager.Tests` (`CommandLineParserTests` 14, `ExtensionScannerTests` 6, `PackagerCliApplicationTests` 8, `TempArtifactRoot` helper) covers `Smartstore.Packager.Cli` and `Smartstore.Packager.Common`.

## Port backlog (Core/Services tests whose production code exists)

Candidates for later milestones (`TreeNodeTests`, `RecurringPaymentTests` and `AutofacTests` are done; `FastPropertyTests` single-property cases and `IsNullOrDefault` are ignored stubs restored in milestone 2): `ConfigurationProviderTests`, `LanguageServiceTests`, `CustomerActivityServiceTests`, `NewsLetterSubscriptionServiceTests`, `CheckoutAttributeParserAndFormatterTests`, `SyncMappingServiceTests`, `LiquidTemplateTests`, and the missing cases of `DataReaderTests`, `CurrencyServiceTests`, `EncryptorTests`.

Larger adapt backlog (needs a design decision per group): Web MVC validators (about 120 tests), routes, `WebApiTests`, authorization attribute tests, `WebHelperTests`, and EF persistence tests.

## Milestone numbers in `[Ignore]` markers

The numbers follow the milestone plan (foundation = 1; 2 Services/Data tests; 3 Web tests; 4 Tools/VS extension; 5 plugin/feature parity audit). Current markers (`grep -rn "Restored in milestone" test tools --include=*.cs`):

| Marker | Tests | Reason |
| --- | --- | --- |
| milestone 2 | `SingletonTests` (6), `FastPropertyTests` (3), `MiscExtensionsTests` (1) | core/services APIs; `Singleton<T>` is replaced by DI, so its tests are a candidate to drop |
| milestone 5 | `BlogPostTests` (1) | blog is a feature-parity question, not a Services/Data or Web test concern |
