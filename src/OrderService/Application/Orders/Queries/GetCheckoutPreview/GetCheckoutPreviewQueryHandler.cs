using OrderService.Application.Abstractions.FeatureFlags;
using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Abstractions.Payments;
using OrderService.Application.Orders.Queries;
using OrderService.Domain.Orders;

namespace OrderService.Application.Orders.Queries.GetCheckoutPreview;

public sealed class GetCheckoutPreviewQueryHandler(IFeatureFlagService featureFlags, IPaymentServiceClient paymentService)
    : IQueryHandler<GetCheckoutPreviewQuery, GetCheckoutPreviewQueryResult>
{
    public async Task<GetCheckoutPreviewQueryResult> HandleAsync(GetCheckoutPreviewQuery query, CancellationToken cancellationToken = default)
    {
        var checkoutFlow = await featureFlags.IsEnabledAsync(FeatureFlagKeys.NewCheckout, query.Customer)
            ? CheckoutFlow.New
            : CheckoutFlow.Legacy;

        var terms = await paymentService.GetPaymentTermsAsync(query.Customer, cancellationToken);

        return new GetCheckoutPreviewQueryResult(query.Customer.Id, query.Customer.Plan, checkoutFlow,
            ShippingPolicy.FeeFor(checkoutFlow), terms.PaymentServiceName, terms.Provider, terms.CommissionRate);
    }
}
