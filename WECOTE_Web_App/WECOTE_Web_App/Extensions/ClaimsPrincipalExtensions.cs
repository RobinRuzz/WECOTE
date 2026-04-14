namespace WECOTE_Web_App.Extensions
{
    using System.Security.Claims;
    using WECOTE_Web_App.BuisnessLogic.Models.Enums;

    public static class ClaimsPrincipalExtensions
    {
        public static bool HasRight(this ClaimsPrincipal user, Right right)
        {
            var claim = user.FindFirst("rights");

            if (claim == null)
                return false;

            var rights = (Right)int.Parse(claim.Value);

            return rights.HasFlag(right);
        }
    }

}
