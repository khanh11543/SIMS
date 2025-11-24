using SIMS.Models;
using SIMS.Models.Enums;
using System.Text.Json;

namespace SIMS.Helpers
{
    public static class SessionHelper
    {
        private const string UserSessionKey = "CurrentUser";

        public static void SetUser(ISession session, User user)
        {
            session.SetString(UserSessionKey, JsonSerializer.Serialize(user));
        }

        public static User? GetUser(ISession session)
        {
            var userJson = session.GetString(UserSessionKey);
            return string.IsNullOrEmpty(userJson) ? null : JsonSerializer.Deserialize<User>(userJson);
        }

        public static User? GetUser(HttpContext context)
        {
            return GetUser(context.Session);
        }

        public static UserRole? GetUserRole(HttpContext context)
        {
            var user = GetUser(context);
            return user?.Role;
        }

        public static int? GetUserId(HttpContext context)
        {
            var user = GetUser(context);
            return user?.Id;
        }

        public static void ClearUser(ISession session)
        {
            session.Remove(UserSessionKey);
        }

        public static bool IsAuthenticated(ISession session)
        {
            return GetUser(session) != null;
        }

        public static bool HasRole(ISession session, UserRole role)
        {
            var user = GetUser(session);
            return user != null && user.Role == role;
        }
    }
}
