using System;

namespace ToolHireSystem
{
    public class User
    {
        private readonly int userId;
        private readonly string username;
        private readonly string password;
        private readonly string role;

        public User()
        {
            userId = 0;
            username = "";
            password = "";
            role = "";
        }

        public User(int userId, string username, string password, string role)
        {
            this.userId = userId;
            this.username = username;
            this.password = password;
            this.role = role;
        }

        public static bool ValidateUser(string username, string password)
        {
            return true;
        }

        public static string GetUserRole(string username)
        {
            return "admin";
        }
    }
}
