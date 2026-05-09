using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureAuthApp.Data;
using SecureAuthApp.Models;
using SecureAuthApp.Services;

namespace SecureAuthApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;
        private readonly HashingService _hasher;
        private readonly CaptchaService _captcha;
        private const int MaxFailedAttempts = 3;
        private const int LockoutMinutes = 1;

        public AuthController(AppDbContext db, HashingService hasher, CaptchaService captcha)
        {
            _db = db;
            _hasher = hasher;
            _captcha = captcha;
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private int? GetLoggedInUserId() =>
            HttpContext.Session.GetString("UserId") is string s ? int.Parse(s) : null;

        // ══════════════════════════════════════════════════════════════════════
        // REGISTER
        // ══════════════════════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Check email uniqueness
            bool emailExists = await _db.Users.AnyAsync(u => u.Email == model.Email);
            if (emailExists)
            {
                ModelState.AddModelError("Email", "البريد الإلكتروني مستخدم بالفعل.");
                return View(model);
            }

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                PasswordHash = _hasher.HashPassword(model.Password)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم إنشاء الحساب بنجاح! يمكنك تسجيل الدخول الآن.";
            return RedirectToAction("Login");
        }

        // ══════════════════════════════════════════════════════════════════════
        // LOGIN
        // ══════════════════════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "بيانات الدخول غير صحيحة.");
                return View(model);
            }

            // Check lockout
            if (user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow)
            {
                var remaining = (user.LockoutEnd.Value - DateTime.UtcNow).Seconds;
                ModelState.AddModelError("",
                    $"الحساب مقفل مؤقتاً. حاول بعد {remaining} ثانية.");
                return View(model);
            }

            // Reset expired lockout
            if (user.LockoutEnd.HasValue && user.LockoutEnd <= DateTime.UtcNow)
            {
                user.LockoutEnd = null;
                user.FailedLoginAttempts = 0;
            }

            // Verify password
            if (!_hasher.VerifyPassword(model.Password, user.PasswordHash))
            {
                user.FailedLoginAttempts++;
                if (user.FailedLoginAttempts >= MaxFailedAttempts)
                {
                    user.LockoutEnd = DateTime.UtcNow.AddMinutes(LockoutMinutes);
                    user.FailedLoginAttempts = 0;
                    await _db.SaveChangesAsync();
                    ModelState.AddModelError("",
                        $"تم قفل الحساب لمدة {LockoutMinutes} دقيقة بسبب تكرار محاولات الدخول الخاطئة.");
                }
                else
                {
                    await _db.SaveChangesAsync();
                    int left = MaxFailedAttempts - user.FailedLoginAttempts;
                    ModelState.AddModelError("",
                        $"كلمة المرور غير صحيحة. متبقي {left} محاولة.");
                }
                return View(model);
            }

            // Success
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;
            await _db.SaveChangesAsync();

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", user.Name);

            return RedirectToAction("Index", "Home");
        }

        // ══════════════════════════════════════════════════════════════════════
        // LOGOUT
        // ══════════════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ══════════════════════════════════════════════════════════════════════
        // RESET PASSWORD  (with CAPTCHA)
        // ══════════════════════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult ResetPassword()
        {
            ViewBag.CaptchaCode = _captcha.GenerateCaptcha(HttpContext.Session);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            // Validate CAPTCHA first
            if (!_captcha.Validate(HttpContext.Session, model.CaptchaInput))
            {
                ModelState.AddModelError("CaptchaInput", "كود CAPTCHA غير صحيح أو منتهي الصلاحية.");
                ViewBag.CaptchaCode = _captcha.GenerateCaptcha(HttpContext.Session);
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.CaptchaCode = _captcha.GenerateCaptcha(HttpContext.Session);
                return View(model);
            }

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
            if (user == null)
            {
                ModelState.AddModelError("Email", "البريد الإلكتروني غير مسجل.");
                ViewBag.CaptchaCode = _captcha.GenerateCaptcha(HttpContext.Session);
                return View(model);
            }

            user.PasswordHash = _hasher.HashPassword(model.NewPassword);
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم تغيير كلمة المرور بنجاح! سجل دخولك.";
            return RedirectToAction("Login");
        }

        // ══════════════════════════════════════════════════════════════════════
        // CHANGE PASSWORD  (authenticated user)
        // ══════════════════════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (GetLoggedInUserId() == null) return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var userId = GetLoggedInUserId();
            if (userId == null) return RedirectToAction("Login");
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FindAsync(userId);
            if (user == null) return RedirectToAction("Login");

            if (!_hasher.VerifyPassword(model.CurrentPassword, user.PasswordHash))
            {
                ModelState.AddModelError("CurrentPassword", "كلمة المرور الحالية غير صحيحة.");
                return View(model);
            }

            user.PasswordHash = _hasher.HashPassword(model.NewPassword);
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم تغيير كلمة المرور بنجاح!";
            return RedirectToAction("Index", "Home");
        }
    }
}
