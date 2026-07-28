using ESignature.BLL.Dto;
using ESignature.BLL.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ESignature.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LogInDto logInDto)
        {
            if (!ModelState.IsValid)
                return View(logInDto);

            var result = await _accountService.LogInAsync(logInDto);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "FIN/VÖEN və ya şifrə yanlışdır.");
                return View(logInDto);
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/SignIn
        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        // POST: /Account/SignIn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(SignInDto signInDto)
        {
            if (!ModelState.IsValid)
                return View(signInDto);

            var result = await _accountService.SignInAsync(signInDto);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Qeydiyyat uğursuz oldu. Məlumatları yoxlayın (FIN/VÖEN, email artıq mövcud ola bilər).");
                return View(signInDto);
            }

            return RedirectToAction("Login");
        }

        // POST: /Account/LogOut
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOut()
        {
            await _accountService.LogOutAsync();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}