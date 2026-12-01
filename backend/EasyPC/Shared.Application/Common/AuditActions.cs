namespace Shared.Application.Common;

public static class AuditActions
{
    public const string Create = "Create";
    public const string Update = "Update";
    public const string Delete = "Delete";
    public const string Read = "Read";
    public const string ReadAll = "ReadAll";
    public const string DeleteAll = "DeleteAll";
    public const string Login = "Login";
    public const string Logout = "Logout";
    public const string Register = "Register";
    public const string RegisterSuccess = "RegisterSuccess";
    public const string LoginSuccess = "LoginSuccess";
    public const string LogoutSuccess = "LogoutSuccess";
    public const string RegisterFailed = "RegisterFailed";
    public const string LoginFailed = "LoginFailed";
    public const string LogoutFailed = "LogoutFailed";
    public const string ChangePassword = "ChangePassword";
    public const string ChangePasswordSuccess = "ChangePasswordSuccess";
    public const string ChangePasswordFailed = "ChangePasswordFailed";
    public const string RefreshToken = "RefreshToken";
    public const string RefreshTokenSuccess = "RefreshTokenSuccess";
    public const string RefreshTokenFailed = "RefreshTokenFailed";
}