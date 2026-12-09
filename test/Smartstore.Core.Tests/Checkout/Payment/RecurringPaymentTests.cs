using System;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using Smartstore.Caching;
using Smartstore.Core.Catalog.Products;
using Smartstore.Core.Checkout.Payment;
using Smartstore.Core.Checkout.Rules;
using Smartstore.Core.Rules;
using Smartstore.Core.Stores;
using Smartstore.Engine;
using Smartstore.Engine.Modularity;
using Smartstore.Test.Common;

namespace Smartstore.Core.Tests.Checkout.Payment;

[TestFixture]
public class RecurringPaymentTests : ServiceTestBase
{
    IPaymentService _paymentService;

    [OneTimeSetUp]
    public new void SetUp()
    {
        var ruleProviderFactoryMock = new Mock<IRuleProviderFactory>();
        ruleProviderFactoryMock.Setup(x => x.GetProvider(RuleScope.Cart, null)).Returns(new Mock<ICartRuleProvider>().Object);

        _paymentService = new PaymentService(
            DbContext,
            new Mock<IStoreContext>().Object,
            null,
            new PaymentSettings { ActivePaymentMethodSystemNames = [] },
            ruleProviderFactoryMock.Object,
            ProviderManager,
            NullCache.Instance,
            new Mock<IRequestCache>().Object,
            new Mock<ITypeScanner>().Object,
            new NullModuleContraint());
    }

    private static RecurringPayment CreatePayment(int cycleLength, RecurringProductCyclePeriod period, bool isActive = true)
    {
        return new RecurringPayment
        {
            CycleLength = cycleLength,
            CyclePeriod = period,
            TotalCycles = 3,
            StartDateUtc = new DateTime(2010, 3, 1),
            CreatedOnUtc = new DateTime(2010, 1, 1),
            IsActive = isActive
        };
    }

    private async Task AssertNextDates(RecurringPayment rp, params DateTime?[] expectedDates)
    {
        for (var i = 0; i < expectedDates.Length; i++)
        {
            (await _paymentService.GetNextRecurringPaymentDateAsync(rp)).ShouldEqual(expectedDates[i]);

            // Add one history record
            if (i < expectedDates.Length - 1)
            {
                rp.RecurringPaymentHistory.Add(new RecurringPaymentHistory());
            }
        }
    }

    [Test]
    public async Task Can_calculate_nextPaymentDate_with_days_as_cycle_period()
    {
        await AssertNextDates(CreatePayment(7, RecurringProductCyclePeriod.Days),
            new DateTime(2010, 3, 1), new DateTime(2010, 3, 8), new DateTime(2010, 3, 15), null);
    }

    [Test]
    public async Task Can_calculate_nextPaymentDate_with_weeks_as_cycle_period()
    {
        await AssertNextDates(CreatePayment(2, RecurringProductCyclePeriod.Weeks),
            new DateTime(2010, 3, 1), new DateTime(2010, 3, 15), new DateTime(2010, 3, 29), null);
    }

    [Test]
    public async Task Can_calculate_nextPaymentDate_with_months_as_cycle_period()
    {
        await AssertNextDates(CreatePayment(2, RecurringProductCyclePeriod.Months),
            new DateTime(2010, 3, 1), new DateTime(2010, 5, 1), new DateTime(2010, 7, 1), null);
    }

    [Test]
    public async Task Can_calculate_nextPaymentDate_with_years_as_cycle_period()
    {
        await AssertNextDates(CreatePayment(2, RecurringProductCyclePeriod.Years),
            new DateTime(2010, 3, 1), new DateTime(2012, 3, 1), new DateTime(2014, 3, 1), null);
    }

    [Test]
    public async Task Next_payment_date_is_null_when_recurring_payment_is_not_active()
    {
        await AssertNextDates(CreatePayment(7, RecurringProductCyclePeriod.Days, isActive: false),
            null, null, null, null);
    }

    [Test]
    public async Task Can_calculate_number_of_remaining_cycle()
    {
        var rp = CreatePayment(2, RecurringProductCyclePeriod.Days);

        (await _paymentService.GetRecurringPaymentRemainingCyclesAsync(rp)).ShouldEqual(3);

        rp.RecurringPaymentHistory.Add(new RecurringPaymentHistory());
        (await _paymentService.GetRecurringPaymentRemainingCyclesAsync(rp)).ShouldEqual(2);

        rp.RecurringPaymentHistory.Add(new RecurringPaymentHistory());
        (await _paymentService.GetRecurringPaymentRemainingCyclesAsync(rp)).ShouldEqual(1);

        rp.RecurringPaymentHistory.Add(new RecurringPaymentHistory());
        (await _paymentService.GetRecurringPaymentRemainingCyclesAsync(rp)).ShouldEqual(0);

        rp.RecurringPaymentHistory.Add(new RecurringPaymentHistory());
        (await _paymentService.GetRecurringPaymentRemainingCyclesAsync(rp)).ShouldEqual(0);
    }
}
