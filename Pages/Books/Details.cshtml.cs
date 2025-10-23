using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Isaila_Cristina_Lab2.Data;
using Isaila_Cristina_Lab2.Models;

namespace Isaila_Cristina_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Isaila_Cristina_Lab2.Data.Isaila_Cristina_Lab2Context _context;

        public DetailsModel(Isaila_Cristina_Lab2.Data.Isaila_Cristina_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);
            if (book == null)
            {
                return NotFound();
            }
            else
            {
                Book = book;
            }
            return Page();
        }
    }
}
