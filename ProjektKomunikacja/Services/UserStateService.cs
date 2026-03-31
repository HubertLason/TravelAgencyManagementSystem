using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace ProjektKomunikacja.Services
{
    public class UserStateService
    {
        private readonly ProtectedSessionStorage _sessionStorage;
        public event Action? OnChange;

        public int UserId { get; private set; }
        public string? UserName { get; private set; }
        public string? UserEmail { get; private set; }
        public string? UserRole { get; private set; }
        public bool IsLoggedIn { get; private set; }

        public UserStateService(ProtectedSessionStorage sessionStorage)
        {
            _sessionStorage = sessionStorage;
        }

        public async Task Login(int id, string name, string email, string roleName)
        {
            UserId = id;
            UserName = name;
            UserEmail = email;
            UserRole = roleName;
            IsLoggedIn = true;

            await _sessionStorage.SetAsync("userId", id);
            await _sessionStorage.SetAsync("userName", name);
            await _sessionStorage.SetAsync("userEmail", email);
            await _sessionStorage.SetAsync("userRole", roleName);

            NotifyStateChanged();
        }

        public async Task Logout()
        {
            UserId = 0;
            UserName = null;
            UserEmail = null;
            UserRole = null;
            IsLoggedIn = false;

            await _sessionStorage.DeleteAsync("userId");
            await _sessionStorage.DeleteAsync("userName");
            await _sessionStorage.DeleteAsync("userEmail");
            await _sessionStorage.DeleteAsync("userRole");

            NotifyStateChanged();
        }

        public async Task InitializeAsync()
        {
            try
            {
                var idResult = await _sessionStorage.GetAsync<int>("userId");
                var nameResult = await _sessionStorage.GetAsync<string>("userName");
                var emailResult = await _sessionStorage.GetAsync<string>("userEmail");
                var roleResult = await _sessionStorage.GetAsync<string>("userRole");

                if (idResult.Success && nameResult.Success)
                {
                    UserId = idResult.Value;
                    UserName = nameResult.Value;
                    UserEmail = emailResult.Value;
                    UserRole = roleResult.Success ? roleResult.Value : "User";
                    IsLoggedIn = true;
                    NotifyStateChanged();
                }
            }
            catch { }
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}