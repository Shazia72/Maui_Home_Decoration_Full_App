using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MauiHomeDecor.Shared.Extensions
{
    public static class Extensions
    {
        public static int GetUserId(this ClaimsPrincipal claim) =>
            Convert.ToInt32(claim.FindFirst(ClaimTypes.NameIdentifier)?.Value);
    }
}
