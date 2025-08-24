using ExpenceLog.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace ExpenceLog.Controllers
{
    [Authorize]
    public class ExpenseController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ExpenseController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Gider listesi
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var expenses = await _context.Expenses
                .Where(e => e.AppUserId == user.Id)
                .OrderByDescending(e => e.Date)
                .ToListAsync();

            return View(expenses);
        }

        // Gider Detayları
        public async Task<IActionResult> Details(int id)
        {
            var expense = await _context.Expenses
                .Include(e => e.AppUser)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (expense == null || expense.AppUserId != _userManager.GetUserId(User))
            {
                return NotFound();
            }

            return View(expense);
        }

        // Yeni Gider Ekleme Sayfası
        public IActionResult Create()
        {
            return View();
        }

        // Yeni Gider Kaydetme İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Expense expense)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                expense.AppUserId = user.Id;
                _context.Add(expense);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(expense);
        }

        // Gider Güncelleme Sayfası
        public async Task<IActionResult> Edit(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);

            if (expense == null || expense.AppUserId != _userManager.GetUserId(User))
            {
                return NotFound();
            }

            return View(expense);
        }

        // Gider Güncelleme İşlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Expense expense)
        {
            if (id != expense.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _userManager.GetUserAsync(User);
                    expense.AppUserId = user.Id;
                    _context.Update(expense);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Expenses.Any(e => e.Id == expense.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(expense);
        }

        // Gider Silme Onayı
        public async Task<IActionResult> Delete(int id)
        {
            var expense = await _context.Expenses
                .FirstOrDefaultAsync(e => e.Id == id);

            if (expense == null || expense.AppUserId != _userManager.GetUserId(User))
            {
                return NotFound();
            }

            return View(expense);
        }

        // Gider Silme İşlemi
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);

            if (expense == null || expense.AppUserId != _userManager.GetUserId(User))
            {
                return NotFound();
            }

            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
       

        public async Task<IActionResult> Charts()
        {
            var user = await _userManager.GetUserAsync(User);
            var expenses = await _context.Expenses
                .Where(e => e.AppUserId == user.Id)
                .ToListAsync();

            var totalAmount = expenses.Sum(e => e.Amount);
            ViewBag.TotalAmount = totalAmount;

            // Aylık dağılım için:
            var monthlyTotals = expenses
                .GroupBy(e => e.Date.ToString("MMMM yyyy"))
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

            ViewBag.Months = monthlyTotals.Keys.ToList();
            ViewBag.Totals = monthlyTotals.Values.ToList();

            // Kategori bazlı giderler:
            var categoryTotals = expenses
                .GroupBy(e => e.Category)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

            ViewBag.Categories = categoryTotals.Keys.ToList();
            ViewBag.CategoryTotals = categoryTotals.Values.ToList();

            return View(expenses);
        }


    }
}

