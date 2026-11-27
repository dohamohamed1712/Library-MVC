using Library.MVC.Models.Entities;
using Microsoft.AspNetCore.Http;

namespace Library.MVC.Extensions;

/// <summary>Small helpers around the session used by the custom login flow.</summary>
public static class SessionExtensions
{
    private const string UserIdKey = "library.userId";
    private const string UserNameKey = "library.userName";
    private const string RoleKey = "library.role";

    public static void SetUser(this ISession session, User user)
    {
        session.SetInt32(UserIdKey, user.Id);
        session.SetString(UserNameKey, user.FullName);
        session.SetString(RoleKey, user.Role);
    }

    public static void ClearUser(this ISession session)
    {
        session.Remove(UserIdKey);
        session.Remove(UserNameKey);
        session.Remove(RoleKey);
    }

    public static int? GetUserId(this ISession session) => session.GetInt32(UserIdKey);

    public static string? GetUserName(this ISession session) => session.GetString(UserNameKey);

    public static bool IsAdmin(this ISession session) =>
        string.Equals(session.GetString(RoleKey), Roles.Admin, StringComparison.OrdinalIgnoreCase);

    public static bool IsLoggedIn(this ISession session) => session.GetUserId() > 0;
}
