using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_GymManagement.Entities.Identity;
using MVC_GymManagement.MailHelper;
using MVC_GymManagement.Services.Interfaces;
using MVC_GymManagement.ViewModels.Account;

namespace MVC_GymManagement.Controllers
{
    [Authorize, AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;

        public AccountController(UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager , IMailService mailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
        }
        #region Login
        [HttpGet, AllowAnonymous]
        public IActionResult Login() => View();

        [HttpPost, ValidateAntiForgeryToken, AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model) 
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null) 
            {
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);

                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");

                if (result.IsLockedOut) 
                {
                    ModelState.AddModelError("", "Account has been Loocked , Please Try Again Later");
                    return View(model);
                }
            }

            ModelState.AddModelError("", "Invalid Email Or Password");
            return View(model);
        }
        #endregion

        #region Logout
        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region Access Denied
        [HttpGet]

        public IActionResult AccessDenied() => View();
        #endregion

        #region Forgot Password
        [HttpGet, AllowAnonymous]
        public IActionResult ForgotPassword() => View();

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgetPasswordViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetLink = Url.Action("ResetPassword", "Account", new 
                {
                    email = model.Email,
                    token = resetToken 
                },
                Request.Scheme);
                await _mailService.SendEmailAsync(new Email
                {
                    To = model.Email,
                    Subject = "Reset Password",
                    Body = EmailTemplate.ResetPassword(user.FirstName, resetLink!)
                }, ct);
            }
            else
            {
                ModelState.AddModelError("", "Invalid Email");
                return View(model);
            }

            return RedirectToAction(nameof(CheckYourInbox));
        }

        [HttpGet]
        public IActionResult CheckYourInbox() => View();
        #endregion

        #region Reset Password
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (email is null || token is null) return BadRequest();
            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null) return RedirectToAction(nameof(Login));
            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }
            TempData["SuccessMessage"] = "Password reset successfully.";
            return RedirectToAction(nameof(Login));
        }
        #endregion
    }
}
