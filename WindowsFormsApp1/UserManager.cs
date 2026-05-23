using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Puzzle15
{
    public static class UserManager
    {
        private static readonly string filePath = "users.json";
        public static User CurrentUser { get; private set; }
        public static List<User> AllUsers { get; private set; } = new List<User>();
        public static bool IsSpeedrunMode { get; set; }

        public static void LoadUsers()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    AllUsers = JsonSerializer.Deserialize<List<User>>(json);

                    if (AllUsers == null)
                    {
                        AllUsers = new List<User>();
                    }
                }
                catch
                {
                    AllUsers = new List<User>();
                }
            }
        }

        public static void SaveUsers()
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;

            string json = JsonSerializer.Serialize(AllUsers, options);
            File.WriteAllText(filePath, json);
        }

        public static bool Login(string name, string password)
        {
            LoadUsers();

            foreach (User user in AllUsers)
            {
                if (user.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    if (user.Password == password)
                    {
                        CurrentUser = user;
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool Register(string name, string password)
        {
            LoadUsers();

            foreach (User user in AllUsers)
            {
                if (user.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            User newUser = new User(name, password);
            AllUsers.Add(newUser);
            CurrentUser = newUser;

            SaveUsers();
            return true;
        }

        public static bool ChangePassword(string oldPassword, string newPassword)
        {
            if (CurrentUser == null || CurrentUser.Name == "Гість" || CurrentUser.Name == "Guest")
            {
                return false;
            }

            if (CurrentUser.Password != oldPassword)
            {
                return false;
            }

            CurrentUser.Password = newPassword;
            SaveUsers();
            return true;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}