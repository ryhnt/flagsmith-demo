using OrderService.Application.Abstractions.Messaging;
using OrderService.Application.Common;

namespace OrderService.Application.Orders.Commands.PlaceOrder;

public sealed record PlaceOrderCommand(UserContext Customer, decimal Amount) : ICommand<PlaceOrderCommandResult>;
