using Microsoft.AspNetCore.Components;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiHomeDecor.Services
{
    public class ApiCaller
    {
        private readonly AppState _appState;
        private readonly AuthState _authState;
        private readonly NavigationManager _navigationManager;
        public ApiCaller(AppState appState, 
            NavigationManager navigationManager, AuthState authState)
        {
            _appState = appState;
            _navigationManager = navigationManager;
            _authState = authState;
        }

        public async Task CallApiAsync(Func<Task> apiCall)
        {
            _appState.ShowLoader();
            try
            {
                await apiCall.Invoke();
            }
            catch(ApiException ex)
            {
                if(ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    //token expired
                    //Alert
                    //redirect usr to login
                    await MauiInterop.AlertAsync("token has expired login again", "Login Expired");
                    _authState.RedirectUrlFromLogin = _navigationManager.Uri;
                    _navigationManager.NavigateTo("/login", replace: true);
                    return;
                }
                await MauiInterop.AlertAsync(ex.Message, "Error");
            }
            catch (Exception ex) 
            {
                await MauiInterop.AlertAsync(ex.Message, "Error");
            }
            finally{
                _appState.HideLoader();
            }
        }
    }
}
