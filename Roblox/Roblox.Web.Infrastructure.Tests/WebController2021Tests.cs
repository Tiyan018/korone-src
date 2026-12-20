using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Roblox.Models.Sessions;
using Roblox.Models.Users;
using Roblox.Web.Infrastructure.Http;
using Roblox.Website.Controllers;

namespace Roblox.Web.Infrastructure.Tests;

public class WebController2021Tests
{
    [Fact]
    public void AuthHome_AnonymousUserIsSentToLogin()
    {
        var controller = CreateController(new RobloxRequestContext());

        var result = Assert.IsType<RedirectResult>(controller.GetAuthHome());

        Assert.Equal("/auth/accountlogin", result.Url);
        Assert.Equal("private, no-store", controller.Response.Headers.CacheControl.ToString());
    }

    [Fact]
    public void AuthHome_AuthenticatedUserIsSentToHome()
    {
        var session = new UserSession(1, "test", DateTime.UtcNow, AccountStatus.Ok, 0, false, "session");
        var controller = CreateController(new RobloxRequestContext { Session = session });

        var result = Assert.IsType<RedirectResult>(controller.GetAuthHome());

        Assert.Equal("/home", result.Url);
    }

    private static WebController2021 CreateController(RobloxRequestContext requestContext)
    {
        var controller = new WebController2021
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
            RequestContextAccessor = new StubRequestContextAccessor(requestContext),
        };
        return controller;
    }

    private sealed class StubRequestContextAccessor(RobloxRequestContext requestContext) : IRobloxRequestContextAccessor
    {
        public RobloxRequestContext Current => requestContext;

        public void SetCurrent(RobloxRequestContext context)
        {
        }
    }
}
