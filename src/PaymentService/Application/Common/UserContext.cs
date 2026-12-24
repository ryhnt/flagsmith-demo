namespace PaymentService.Application.Common;

// Flag değerlendirmesinde kullanılan kimlik. Tüm servislerde aynı Id ve aynı trait adları kullanılır.
public sealed record UserContext(string Id, string Plan);
