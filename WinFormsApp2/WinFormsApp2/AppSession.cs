using WinFormsApp2.Models;

namespace WinFormsApp2
{
    public static class AppSession
    {
        public static User? CurrentUser { get; private set; }
        public static bool IsAuthenticated => CurrentUser != null;

        public static void SignIn(User user) => CurrentUser = user;
        public static void SignOut() => CurrentUser = null;
    }
}