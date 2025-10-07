using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using RBACService.Data;

namespace RBACService.Middleware
{
    /// <summary>
    /// Middleware to simulate user authentication based on a custom 'X-User-Id' header.
    /// This allows testing authorization logic without a full login system.
    /// </summary>
    public class FakeAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public FakeAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
        {
            // Check if the 'X-User-Id' header is present in the request.
            if (context.Request.Headers.TryGetValue("X-User-Id", out var userIdValue))
            {
                if (int.TryParse(userIdValue, out int userId))
                {
                    // Find the user in the database based on the provided ID.
                    var user = await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);

                    if (user != null)
                    {
                        // If user is found, create a claims identity for them.
                        var claims = new[]
                        {
                            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                            new Claim(ClaimTypes.Name, user.Username),
                            new Claim(ClaimTypes.Role, user.Role.ToString()),
                            new Claim("Department", user.Department) // Custom claim for department
                        };
                        
                        var identity = new ClaimsIdentity(claims, "FakeAuth");
                        context.User = new ClaimsPrincipal(identity);
                    }
                }
            }

            // Call the next middleware in the pipeline.
            await _next(context);
        }
    }

    // Dummy handler for the custom auth scheme
    public class FakeAuthHandler : Microsoft.AspNetCore.Authentication.AuthenticationHandler<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions>
    {
        public FakeAuthHandler(Microsoft.Extensions.Options.IOptionsMonitor<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions> options, Microsoft.Extensions.Logging.ILoggerFactory logger, System.Text.Encodings.Web.UrlEncoder encoder) : base(options, logger, encoder)
        {
        }

        protected override Task<Microsoft.AspNetCore.Authentication.AuthenticateResult> HandleAuthenticateAsync()
        {
            if (Context.User?.Identity?.IsAuthenticated == true)
            {
                return Task.FromResult(Microsoft.AspNetCore.Authentication.AuthenticateResult.Success(new Microsoft.AspNetCore.Authentication.AuthenticationTicket(Context.User, "Custom")));
            }
            return Task.FromResult(Microsoft.AspNetCore.Authentication.AuthenticateResult.Fail("Not authenticated"));
        }
    }
}
