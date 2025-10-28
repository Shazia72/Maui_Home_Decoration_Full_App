using CommunityToolkit.Maui.Alerts;
using MauiHomeDecor.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiHomeDecor.Services
{
    public static class MauiInterop
    {
        private readonly static Page _page = App.Current.Windows[0].Page;
        public static async Task ShowToastAsync(string msg) => await Toast.Make(msg).Show();
        public static async Task AlertAsync(string msg, string title="Alert")
        {
            await _page.DisplayAlert(title, msg, "OK");
        }
        public static async Task<bool> ConfirmAsync(string msg, string title = "Confirm")
        {
            return await _page.DisplayAlert(title, msg, "Yes","No");
        }
        public static void SaveToStorage(string userDataKey, LoggedInUser user)
        {

        }

        public static void GetFromStorage<LoggedInUser>(string userDataKey, string user)
        {
            //LoggedInUser user;
            
        }
    }
}
