using PaymentService.Application.Common;

namespace PaymentService.Api;

public static class HttpRequestExtensions
{
    public const string UserIdHeader = "X-User-Id";
    public const string UserPlanHeader = "X-User-Plan";

    // OrderService kullanıcı bilgisini header ile iletir: her serviste aynı kullanıcı kimliği.
    public static UserContext GetUserContext(this HttpRequest request) => new(
        request.Headers[UserIdHeader].FirstOrDefault() ?? "anonymous",
        request.Headers[UserPlanHeader].FirstOrDefault() ?? "standard");
}
