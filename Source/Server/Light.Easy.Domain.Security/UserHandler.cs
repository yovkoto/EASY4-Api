namespace Light.Easy.Domain.Security
{
    using System.Collections.Concurrent;

    public static class UserHandler
    {
        private static readonly ConcurrentDictionary<(string Username, string WindowId), UserInfo> Users = new ConcurrentDictionary<(string, string), UserInfo>();

        public static void AddOrUpdateUser(UserInfo user)
        {
            var key = (user.Username, user.WindowId);
            Users.AddOrUpdate(key, user, (k, oldValue) => user);
        }

        public static UserInfo GetUser(string username, string windowId)
        {
            var key = (username, windowId);
            Users.TryGetValue(key, out var user);
            return user;
        }

        public static void RemoveUser(string username, string windowId)
        {
            var key = (username, windowId);
            Users.TryRemove(key, out _);
        }
    }
}
