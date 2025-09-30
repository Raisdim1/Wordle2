using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wordle.Models;

namespace Wordle.Controllers
{
    public class WordsController : Controller
    {
        private readonly WordleContext _context;

        public WordsController(WordleContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? length)
        {
            var words = from w in _context.Words select w;

            if (length.HasValue)
                words = words.Where(w => w.Length == length.Value);

            return View(await words.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var word = await _context.Words.FirstOrDefaultAsync(m => m.Id == id);
            if (word == null) return NotFound();

            return View(word);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Letters,Length")] Word word)
        {
            if (ModelState.IsValid)
            {
                _context.Add(word);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(word);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var word = await _context.Words.FindAsync(id);
            if (word == null) return NotFound();
            return View(word);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Letters,Length,Created")] Word word)
        {
            if (id != word.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(word);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Words.Any(e => e.Id == word.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(word);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var word = await _context.Words.FirstOrDefaultAsync(m => m.Id == id);
            if (word == null) return NotFound();

            return View(word);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var word = await _context.Words.FindAsync(id);
            _context.Words.Remove(word);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
