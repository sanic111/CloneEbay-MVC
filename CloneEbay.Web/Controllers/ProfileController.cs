using CloneEbay.Web.Helpers;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using Services.Security;

namespace CloneEbay.Web.Controllers;

/// <summary>Member 1: view / update personal information, change password.</summary>
[Authorize]
public class ProfileController : Controller
{
    private readonly IAccountService _accounts;
    private readonly IJwtTokenService _jwt;
    private readonly AvatarUploader _avatars;

    public ProfileController(IAccountService accounts, IJwtTokenService jwt, AvatarUploader avatars)
    {
        _accounts = accounts;
        _jwt = jwt;
        _avatars = avatars;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var user = _accounts.GetById(User.GetUserId());
        if (user == null)
        {
            AuthCookie.Clear(HttpContext);
            return RedirectToAction("Login", "Auth");
        }
        return View(ToViewModel(user));
    }

    [HttpPost]
    public async Task<IActionResult> Index(ProfileViewModel vm)
    {
        var userId = User.GetUserId();
        var user = _accounts.GetById(userId);
        if (user == null) return RedirectToAction("Login", "Auth");

        // read-only fields are not posted back
        vm.Email = user.Email ?? "";
        vm.Role = user.Role ?? "";
        vm.CreatedAt = user.CreatedAt;
        vm.AvatarUrl = user.AvatarURL;

        if (!ModelState.IsValid) return View(vm);

        var newAvatar = user.AvatarURL;
        string? uploaded = null;
        if (vm.AvatarFile != null && vm.AvatarFile.Length > 0)
        {
            var (url, error) = await _avatars.SaveAsync(vm.AvatarFile, userId);
            if (error != null)
            {
                ModelState.AddModelError(nameof(vm.AvatarFile), error);
                return View(vm);
            }
            uploaded = url;
            newAvatar = url;
        }

        var result = _accounts.UpdateProfile(userId, vm.Username, newAvatar);
        if (!result.Success)
        {
            if (uploaded != null) _avatars.DeleteLocal(uploaded); // do not keep an orphan file
            ModelState.AddModelError(string.Empty, result.Message);
            return View(vm);
        }

        if (uploaded != null) _avatars.DeleteLocal(user.AvatarURL);

        // the name / avatar are claims of the JWT -> issue a fresh token with the same remaining lifetime
        var fresh = _accounts.GetById(userId);
        if (fresh != null)
        {
            var left = User.RemainingLifetime() ?? TimeSpan.FromHours(2);
            var persistent = left > TimeSpan.FromHours(3);
            AuthCookie.Issue(HttpContext, _jwt.Generate(fresh, left), persistent ? DateTimeOffset.UtcNow.Add(left) : null);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [HttpPost]
    public IActionResult ChangePassword(ChangePasswordViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var result = _accounts.ChangePassword(User.GetUserId(), vm.CurrentPassword, vm.NewPassword);
        if (!result.Success)
        {
            ModelState.AddModelError(result.ErrorCode == "WRONG_PASSWORD" ? nameof(vm.CurrentPassword) : string.Empty, result.Message);
            return View(vm);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private static ProfileViewModel ToViewModel(BusinessObjects.Models.User user) => new()
    {
        Email = user.Email ?? "",
        Role = user.Role ?? "",
        CreatedAt = user.CreatedAt,
        AvatarUrl = user.AvatarURL,
        Username = user.Username ?? ""
    };
}
