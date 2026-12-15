using CloneEbay.Web.Helpers;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Services;
using Services.Security;

namespace CloneEbay.Web.Controllers;

/// <summary>Member 1: register, confirm e-mail, login / logout.</summary>
[AllowAnonymous]
public class AuthController : Controller
{
    private readonly IAuthService _auth;
    private readonly IJwtTokenService _jwt;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService auth, IJwtTokenService jwt, IWebHostEnvironment env, ILogger<AuthController> logger)
    {
        _auth = auth;
        _jwt = jwt;
        _env = env;
        _logger = logger;
    }

    // ------------------------------------------------------------ register
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new RegisterViewModel());
    }

    [HttpPost, EnableRateLimiting("auth")]
    public IActionResult Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var result = _auth.Register(new RegisterRequest
        {
            Username = vm.Username,
            Email = vm.Email,
            Password = vm.Password,
            ConfirmPassword = vm.ConfirmPassword
        }, BuildConfirmLink);

        if (!result.Success || result.Data == null)
        {
            ModelState.AddModelError(result.ErrorCode == "EMAIL_EXISTS" ? nameof(vm.Email) : string.Empty, result.Message);
            return View(vm);
        }

        return View("RegisterSuccess", new RegisterSuccessViewModel
        {
            Email = result.Data.Email,
            EmailSent = result.Data.EmailSent,
            // no SMTP in development -> show the link so the flow can be tested
            DevConfirmLink = _env.IsDevelopment() && !result.Data.EmailSent ? result.Data.ConfirmLink : null
        });
    }

    // ------------------------------------------------------------ e-mail confirmation
    [HttpGet]
    public IActionResult ConfirmEmail(string? email, string? token)
    {
        var result = _auth.ConfirmEmail(email, token);
        return View(new ConfirmEmailViewModel { Success = result.Success, Message = result.Message });
    }

    [HttpGet]
    public IActionResult ResendConfirmation() => View(new ResendConfirmationViewModel());

    [HttpPost, EnableRateLimiting("auth")]
    public IActionResult ResendConfirmation(ResendConfirmationViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var result = _auth.ResendConfirmation(vm.Email, BuildConfirmLink);
        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Login));
    }

    // ------------------------------------------------------------ login / logout
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost, EnableRateLimiting("auth")]
    public IActionResult Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var result = _auth.Login(vm.Email, vm.Password);
        if (!result.Success || result.Data == null)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            ViewBag.CanResend = result.ErrorCode == "EMAIL_NOT_CONFIRMED";
            return View(vm);
        }

        var user = result.Data;
        var lifetime = vm.RememberMe ? TimeSpan.FromDays(7) : TimeSpan.FromHours(2);
        var token = _jwt.Generate(user, lifetime);
        AuthCookie.Issue(HttpContext, token, vm.RememberMe ? DateTimeOffset.UtcNow.Add(lifetime) : null);

        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            return LocalRedirect(vm.ReturnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost, Authorize]
    public IActionResult Logout()
    {
        _logger.LogInformation("User {UserId} logged out", User.GetUserId());
        AuthCookie.Clear(HttpContext);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    // ------------------------------------------------------------ helpers
    private string BuildConfirmLink(string email, string token) =>
        Url.Action("ConfirmEmail", "Auth", new { email, token }, Request.Scheme)!;

}
