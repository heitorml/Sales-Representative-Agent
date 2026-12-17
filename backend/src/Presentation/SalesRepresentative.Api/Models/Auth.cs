namespace SalesRepresentative.Api.Models
{

    public record LoginRequest(string Email, string Password);
    public record ForgotPasswordRequest(string Email);
    public record ConfirmCodeRequest(string Email, string Code);
    public record ResetPasswordRequest(string Email, string Code, string NewPassword);

}
