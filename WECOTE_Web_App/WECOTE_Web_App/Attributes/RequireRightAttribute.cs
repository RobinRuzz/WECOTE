namespace WECOTE_Web_App.Attributes
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using WECOTE_Web_App.Extensions;
    using WECOTE_Web_App.BuisnessLogic.Models.Enums;

    public class RequireRightAttribute : Attribute, IAuthorizationFilter
    {
        private readonly Right right;

        public RequireRightAttribute(Right right)
        {
            this.right = right;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (!user.Identity.IsAuthenticated)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            if (!user.HasRight(right))
            {
                context.Result = new ForbidResult();
            }
        }
    }

}
