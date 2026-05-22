using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ApplyingTriggers.Models;

namespace ApplyingTriggers.Controllers
{
    public class FeeTransactionsController : Controller
    {
        private readonly AppDbContext _context;

        public FeeTransactionsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: FeeTransactions
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.FeeTransactions.Include(f => f.Student);
            return View(await appDbContext.ToListAsync());
        }

        // GET: FeeTransactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feeTransaction = await _context.FeeTransactions
                .Include(f => f.Student)
                .FirstOrDefaultAsync(m => m.TransactionId == id);
            if (feeTransaction == null)
            {
                return NotFound();
            }

            return View(feeTransaction);
        }

        // GET: FeeTransactions/Create
        public IActionResult Create()
        {
            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Email");
            return View();
        }

        // POST: FeeTransactions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TransactionId,StudentId,TransactionDate,PaymentMode,PaymentAmount")] FeeTransaction feeTransaction)
        {
            if (ModelState.IsValid)
            {
                var totalPaid = await _context.FeeTransactions
                    .Where(f => f.StudentId == feeTransaction.StudentId)
                    .SumAsync(f => (decimal?)f.PaymentAmount) ?? 0;

                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.StudentId == feeTransaction.StudentId);

                var courseFee = await _context.CourseDetails
                    .Where(c => c.CourseCode == student.CourseCode)
                    .Select(c => c.Price)
                    .FirstOrDefaultAsync();

                if (totalPaid >= courseFee)
                {
                    ModelState.AddModelError("", "Full fee already paid. No more transactions allowed.");
                }
                else if (totalPaid + feeTransaction.PaymentAmount > courseFee)
                {
                    ModelState.AddModelError("", "Payment exceeds course fee.");
                }
                else
                {
                    await _context.Database.ExecuteSqlRawAsync(
                        @"Insert into FeeTransactions (StudentId, TransactionDate, PaymentMode, PaymentAmount)
                  Values ({0},{1},{2},{3})",
                        feeTransaction.StudentId,
                        feeTransaction.TransactionDate,
                        feeTransaction.PaymentMode,
                        feeTransaction.PaymentAmount);

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Email", feeTransaction.StudentId);
            return View(feeTransaction);
        }

        // GET: FeeTransactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feeTransaction = await _context.FeeTransactions.FindAsync(id);
            if (feeTransaction == null)
            {
                return NotFound();
            }
            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Email", feeTransaction.StudentId);
            return View(feeTransaction);
        }

        // POST: FeeTransactions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TransactionId,StudentId,TransactionDate,PaymentMode,PaymentAmount")] FeeTransaction feeTransaction)
        {
            if (id != feeTransaction.TransactionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(feeTransaction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FeeTransactionExists(feeTransaction.TransactionId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Email", feeTransaction.StudentId);
            return View(feeTransaction);
        }

        // GET: FeeTransactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feeTransaction = await _context.FeeTransactions
                .Include(f => f.Student)
                .FirstOrDefaultAsync(m => m.TransactionId == id);
            if (feeTransaction == null)
            {
                return NotFound();
            }

            return View(feeTransaction);
        }

        // POST: FeeTransactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var feeTransaction = await _context.FeeTransactions.FindAsync(id);
            if (feeTransaction != null)
            {
                _context.FeeTransactions.Remove(feeTransaction);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FeeTransactionExists(int id)
        {
            return _context.FeeTransactions.Any(e => e.TransactionId == id);
        }
    }
}
