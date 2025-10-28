using MauiHomeDecor.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiHomeDecor.Services
{
    public class AuthState
    {
        const string UserDataKey = "";
        public AuthState()
        {

            LoggedInUser loggedInUser = null; // MauiInterop.GetFromStorage<LoggedInUser?>(UserDataKey, null);
            if (loggedInUser != null)
            {
                User = loggedInUser;
                IsLoggedIn = true;
            }
        }

        public bool IsLoggedIn {  get; set; }
        public LoggedInUser User { get; set; }
        public string RedirectUrlFromLogin { get; set; }
        public void Login(LoggedInUser user)
        {
            MauiInterop.SaveToStorage(UserDataKey, user);
            User = user;
            IsLoggedIn = true;
        }
        
    }
}
