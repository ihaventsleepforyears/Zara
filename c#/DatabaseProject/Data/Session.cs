namespace DatabaseProject.Data
{
    internal static class Session
    {
        internal static int AccountId { get; set; }

        internal static string Login { get; set; }

        internal static string Role { get; set; }

        internal static void Clear()
        {
            AccountId = 0;
            Login = null;
            Role = null;
        }
    }
}
