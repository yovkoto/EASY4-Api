namespace Light.Easy.Domain.Security
{
    using System;
    using System.Linq;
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

        public static UserInfo GetUser(string windowId)
        {
            var u = UserHandler.Users.Where(x => x.Key.WindowId == windowId).FirstOrDefault();

            return u.Value;
        }

        public static void RemoveUser(string username, string windowId)
        {
            var key = (username, windowId);
            Users.TryRemove(key, out _);
        }

        public static int Count
        {
            get
            {
                return UserHandler.Users == null ? 0 : UserHandler.Users.Count;
            }
        }
    }
}
