using Blazored.LocalStorage;
using JWTDemo.Shared.Models;
using Microsoft.AspNetCore.Components.Authorization;
using RoleBasedAuth.Client.Utility;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace RoleBasedAuth.Client.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _authStateProvider;
        public AuthService(HttpClient httpClient, AuthenticationStateProvider authStateProvider, ILocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _authStateProvider = authStateProvider;
            _localStorage = localStorage;
        }

        public async Task<RegisterResult> Register(RegisterModel registerModel)
        {
            var result = await _httpClient.PostAsJsonAsync("api/register", registerModel);
            return await result.Content.ReadFromJsonAsync<RegisterResult>();
        }

        public async Task<LoginResult> Login(LoginModel loginModel)
        {
            var response = await _httpClient.PostAsJsonAsync("api/login", loginModel);
            var loginResult = await response.Content.ReadFromJsonAsync<LoginResult>();
            if (!response.IsSuccessStatusCode)
            {
                return loginResult!;
            }

            await _localStorage.SetItemAsync("authToken", loginResult!.Token);
            ((CustomAuthenticationStateProvider)_authStateProvider).MarkUserAsAuthenticated(loginResult.Token!);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", loginResult.Token);
            return loginResult;

        }

            public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");
            ((CustomAuthenticationStateProvider)_authStateProvider).MarkUserAsLoggedOut();
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        public async Task<RegisterResult> ForgotPassword(ResetPasswordDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/login/forgotpassword", model);
            var result = await response.Content.ReadFromJsonAsync<RegisterResult>();
            return result!;
        }

        public async Task<RegisterResult> ResetForgotPassword(ResetPasswordDto model)
        {
            var response = await _httpClient.PostAsJsonAsync("api/login/resetforgotpassword", model);
            var result = await response.Content.ReadFromJsonAsync<RegisterResult>();
            return result!;
        }

    }
}


    

