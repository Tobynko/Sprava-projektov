using Microsoft.AspNetCore.Mvc;
using Zadanie.Models;
using Zadanie.Services;
using Serilog;

namespace Zadanie.Controllers
{
    /// Controller pre autentifikáciu (prihlásenie/odhlásenie)
    public class LoginController : Controller
    {
        private readonly IAuthenticationService _authService;

        /// Konštruktor s Dependency Injection
        public LoginController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        // napr /Account/Login
        // Zobrazí prihlasovací formulár
        [HttpGet]
        public IActionResult Login()
        {
            // Ak je užívateľ už prihlásený, presmeruj na projekty
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Projects");
            }

            return View();
        }

        // napr /Account/Login
        // Spracuje prihlásenie
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Validácia cez AuthenticationService
            if (_authService.ValidateCredentials(model.Username, model.Password))
            {
                // Ulož do Session (stateful authentication)
                HttpContext.Session.SetString("Username", model.Username);
                HttpContext.Session.SetString("IsAuthenticated", "true");

                Log.Information("Úspešné prihlásenie: Užívateľ '{Username}' z IP {IpAddress}", 
                model.Username, HttpContext.Connection.RemoteIpAddress);

                return RedirectToAction("Index", "Projects");
            }

            Log.Warning("Neúspešný pokus o prihlásenie: Užívateľ '{Username}' z IP {IpAddress}", 
            model.Username,HttpContext.Connection.RemoteIpAddress);

            // Nesprávne prihlasovacie údaje
            ModelState.AddModelError(string.Empty, "Nesprávne používateľské meno alebo heslo.");
            return View(model);
        }

        // napr /Account/Logout
        // Odhlási používateľa
        public IActionResult Logout()
        {
            var username = HttpContext.Session.GetString("Username");

            // Vymaž Session
            HttpContext.Session.Clear();

            Log.Information("Odhlásenie: Užívateľ '{Username}'", username ?? "neznámy");

            return RedirectToAction("Login");
        }

        // kontrola či je užívateľ prihlásený
        private bool IsUserLoggedIn()
        {
            var isAuthenticated = HttpContext.Session.GetString("IsAuthenticated");
            return isAuthenticated == "true";
        }
    }
}
