using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using System.Security.Claims;
using Isuv.Services.Shared.Services;
using Isuv.ManagementApp.Data;

namespace Isuv.ManagementApp.Authentication
{
    public class AuthenticationStateService : AuthenticationStateProvider
    {
        private readonly IsuvInstance _isuvInstance;
        private readonly NegotiateAuthorizationServiceImpl _negotiateAuthService;
        private readonly BasicAuthorizationServiceImpl _authorizationService;
        private readonly NavigationManager _navManager;
        private readonly IJSRuntime _jsRuntime;

        private User? _user = null;

        // to avoid token request spam, permit only one auto login, when user is signed out
        private int autoLoginTriesLeft = 1;
        public bool CanTryAutoLogin 
        {
            get
            {
                if (autoLoginTriesLeft == 1)
                {
                    autoLoginTriesLeft = 0;
                    return true;
                }
                else return false;
            }
        }

        public AuthenticationStateService(IsuvInstance isuvInstance, NegotiateAuthorizationServiceImpl negotiateAuthService, BasicAuthorizationServiceImpl authService, NavigationManager navManager, IJSRuntime jsRuntime)
        {
            _isuvInstance = isuvInstance;
            _negotiateAuthService = negotiateAuthService;
            _authorizationService = authService;
            _navManager = navManager;
            _jsRuntime = jsRuntime;
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            if (_user.HasValue)
                return GenerateAuthenticationState();
            else
                return GenerateAnonymousAuthenticationState();
        }

        public async Task<bool> LoginAsync() // Win auth
        {
            if (_user.HasValue) // Already logged in
                return true;

            var authenticated = false;

            var token = await FetchTokenFromWindowsAuth();
            if(token is not null) // Proceed with Windows Auth (otherwise revert to password auth)
            {
                _user = _negotiateAuthService.TryGetUser(token.Replace("Negotiate ", ""));
                if(_user.HasValue)
                {
                    NotifyAuthenticationStateChanged(GenerateAuthenticationState());
                    authenticated = true;
                }
            }

            return authenticated;
        }

        public bool Login(string username, string password) // Password auth
        {
            if (_user.HasValue) // Already logged in
                return true;

            var authenticated = false;

            try
            {
                _user = _authorizationService.IdentityStore.Authenticate(username, password);
                if (_user.HasValue)
                {
                    NotifyAuthenticationStateChanged(GenerateAuthenticationState());
                    authenticated = true;
                }
            }
            catch (Exception exc)
            {
                _isuvInstance.WriteLog(LogType.Error, $"Exception authenticating user {username} with password: {password}");
                _isuvInstance.WriteLog(LogType.Error, exc.Message);
            }

            return authenticated;
        }

        public void Logout()
        {
            _user = null;
            autoLoginTriesLeft = 1;

            NotifyAuthenticationStateChanged(GenerateAnonymousAuthenticationState());
        }

        private async Task<string> FetchTokenFromWindowsAuth()
        {
            var url = _navManager.BaseUri + ControllerRoutes.User.SSPI_Login_full;

            try
            {
                var token = await _jsRuntime.InvokeAsync<string>("fetchAuthToken", url);
                return token;
            }
            catch (Exception exc)
            {
                _isuvInstance.WriteLog(LogType.Error, $"Failed fetching auth token with JSInterop from url: {url} with exception:\n{exc}");
                return null;
            }
        }

        private Task<AuthenticationState> GenerateAuthenticationState()
        {
            if (_user.HasValue)
            {
                var result = _user.Value;
                var claims = new[] {
                    new Claim(ClaimTypes.NameIdentifier, result.Uid),
                    new Claim(ClaimTypes.Name, result.FullName),
                    new Claim(ClaimTypes.Role, result.Role.ToString()),
                    new Claim(ClaimTypes.Role, result.Type.ToString()),
                    new Claim(ClaimTypes.Email, result.Email.ToString()),
                };

                // Scheme name is hardcoded
                var claimsIdentity = new ClaimsIdentity(claims, "BasicScheme");
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                return Task.FromResult(new AuthenticationState(claimsPrincipal));
            }
            else
            {
                return GenerateAnonymousAuthenticationState();
            }
        }

        private Task<AuthenticationState> GenerateAnonymousAuthenticationState()
        {
            var anonymousClaimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity());
            return Task.FromResult(new AuthenticationState(anonymousClaimsPrincipal));
        }
    }
}
