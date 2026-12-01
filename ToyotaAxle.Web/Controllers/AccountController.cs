using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToyotaAxle.Web.Data;
using ToyotaAxle.Web.Models;

namespace ToyotaAxle.Web.Controllers;

public sealed class AccountController(
    ToyotaAxleRepository repository,
    IPasswordHasher<ApplicationUser> passwordHasher) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null) => View(new LoginInput { ReturnUrl = returnUrl });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(input);

        var user = await repository.GetUserAsync(input.UserName, cancellationToken);
        var now = DateTime.UtcNow;
        if (user is null || user.LockoutUntilUtc > now)
        {
            ModelState.AddModelError(string.Empty, "Username or password is incorrect, or the account is temporarily locked.");
            return View(input);
        }

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, input.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            await repository.RecordFailedLoginAsync(user.Id, cancellationToken);
            ModelState.AddModelError(string.Empty, "Username or password is incorrect, or the account is temporarily locked.");
            return View(input);
        }

        await repository.ResetLoginFailuresAsync(user.Id, cancellationToken);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            new(ClaimTypes.Name, user.UserName),
            new("user_id", user.Id.ToString(System.Globalization.CultureInfo.InvariantCulture))
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        if (!string.IsNullOrWhiteSpace(input.ReturnUrl) && Url.IsLocalUrl(input.ReturnUrl))
            return LocalRedirect(input.ReturnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}
