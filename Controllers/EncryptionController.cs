using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureAuthApp.Data;
using SecureAuthApp.Models;
using SecureAuthApp.Services;

namespace SecureAuthApp.Controllers
{
    public class EncryptionController : Controller
    {
        private readonly AppDbContext _db;
        private readonly EncryptionService _enc;

        public EncryptionController(AppDbContext db, EncryptionService enc)
        {
            _db = db;
            _enc = enc;
        }

        private int? GetUserId() =>
            HttpContext.Session.GetString("UserId") is string s ? int.Parse(s) : null;

        // ══════════════════════════════════════════════════════════════════════
        // INDEX — list all encrypted entries + decrypt inline
        // ══════════════════════════════════════════════════════════════════════
        [HttpGet]
        public async Task<IActionResult> Index(int? decryptId)
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Auth");

            var items = await _db.EncryptedTexts
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            var vm = new EncryptionListViewModel { Items = items };

            if (decryptId.HasValue)
            {
                var entry = items.FirstOrDefault(e => e.Id == decryptId);
                if (entry != null)
                {
                    vm.DecryptedText = _enc.Decrypt(entry.CipherText, entry.EncryptionKey, entry.IV);
                    vm.DecryptedId = decryptId;
                }
            }

            return View(vm);
        }

        // ══════════════════════════════════════════════════════════════════════
        // ENCRYPT — save new encrypted text
        // ══════════════════════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult Encrypt()
        {
            if (GetUserId() == null) return RedirectToAction("Login", "Auth");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Encrypt(EncryptViewModel model)
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Auth");
            if (!ModelState.IsValid) return View(model);

            var (cipher, key, iv) = _enc.Encrypt(model.PlainText);

            _db.EncryptedTexts.Add(new EncryptedText
            {
                UserId = userId.Value,
                OriginalLabel = model.Label,
                CipherText = cipher,
                EncryptionKey = key,
                IV = iv
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم تشفير النص وحفظه بنجاح!";
            return RedirectToAction("Index");
        }

        // ══════════════════════════════════════════════════════════════════════
        // DELETE — remove an encrypted entry
        // ══════════════════════════════════════════════════════════════════════
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            if (userId == null) return RedirectToAction("Login", "Auth");

            var entry = await _db.EncryptedTexts
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
            if (entry != null)
            {
                _db.EncryptedTexts.Remove(entry);
                await _db.SaveChangesAsync();
                TempData["Success"] = "تم الحذف بنجاح.";
            }
            return RedirectToAction("Index");
        }
    }
}
