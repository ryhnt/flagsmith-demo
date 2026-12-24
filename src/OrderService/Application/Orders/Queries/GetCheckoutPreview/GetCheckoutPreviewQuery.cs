using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Common;
using OrderService.Application.Orders.Queries;

namespace OrderService.Application.Orders.Queries.GetCheckoutPreview;

// Sipariş oluşturmadan, bu müşteri şimdi sipariş verse hangi akıştan geçeceğini döndürür. Hiçbir şey yazmaz.
public sealed record GetCheckoutPreviewQuery(UserContext Customer) : IQuery<GetCheckoutPreviewQueryResult>;
