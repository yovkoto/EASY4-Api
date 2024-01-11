namespace Light.Easy.Domain.Security
{
    using System.Collections.Concurrent;

    public static class UserHandler
    {
        private static readonly ConcurrentDictionary<(string Username, string WindowId), UserInfo> users = new ConcurrentDictionary<(string, string), UserInfo>();

        public static void AddOrUpdateUser(UserInfo user)
        {
            var key = (user.Username, user.WindowId);
            users.AddOrUpdate(key, user, (k, oldValue) => user);
        }

        public static UserInfo GetUser(string username, string windowId)
        {
            var key = (username, windowId);
            users.TryGetValue(key, out var user);
            return user;
        }

        public static void RemoveUser(string username, string windowId)
        {
            var key = (username, windowId);
            users.TryRemove(key, out _);
        }
    }
}
