using BillingService.Application.Abstractions.Messaging;
using BillingService.Application.Payments.Services;

namespace BillingService.Application.Payments.Queries.GetPaymentTerms;

public sealed class GetPaymentTermsQueryHandler(PaymentTermsResolver termsResolver)
    : IQueryHandler<GetPaymentTermsQuery, GetPaymentTermsQueryResult>
{
    public async Task<GetPaymentTermsQueryResult> HandleAsync(GetPaymentTermsQuery query, CancellationToken cancellationToken = default)
    {
        var terms = await termsResolver.ResolveAsync(query.Customer);
        return new GetPaymentTermsQueryResult(terms.Provider, terms.CommissionRate);
    }
}
