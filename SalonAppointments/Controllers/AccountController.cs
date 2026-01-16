using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalonAppointments.Models;

namespace SalonAppointments.Controllers;

[Route("api/account")]
[ApiController]
[IgnoreAntiforgeryToken] // handled at Blazor level; API endpoints are posted via regular forms
public class AccountController : ControllerBase
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromForm] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return LocalRedirect("/account/login?error=invalid");
        }

        if (!user.IsActive)
        {
            return LocalRedirect("/account/login?error=disabled");
        }

        var result = await _signInManager.PasswordSignInAsync(
            user, 
            request.Password, 
            isPersistent: false, 
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            var target = string.IsNullOrEmpty(request.ReturnUrl) ? "/" : request.ReturnUrl;
            return Redirect(target);
        }

        if (result.IsLockedOut)
        {
            return Redirect("/account/login?error=locked");
        }

        return Redirect("/account/login?error=invalid");
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromForm] RegisterRequest request)
    {
        if (request.Password != request.ConfirmPassword)
        {
            return LocalRedirect("/account/register?error=password_mismatch");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            PhoneNumber = string.IsNullOrEmpty(request.Phone) ? null : request.Phone,
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, UserRoles.User);
            await _signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect("/");
        }

        var error = result.Errors.FirstOrDefault()?.Code ?? "unknown";
        return Redirect($"/account/register?error={error}");
    }

    [HttpGet("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return LocalRedirect("/account/login");
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? ReturnUrl { get; set; }
}

public class RegisterRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

