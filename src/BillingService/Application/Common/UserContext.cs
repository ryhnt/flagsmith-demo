namespace BillingService.Application.Common;

// Kullanıcı kimliği. Tüm servislerde aynı Id ve aynı trait adları kullanılır.
public sealed record UserContext(string Id, string Plan);
