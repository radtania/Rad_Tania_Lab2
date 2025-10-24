using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rad_Tania_Lab2.Data;
using Rad_Tania_Lab2.Models;

namespace Rad_Tania_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Rad_Tania_Lab2.Data.Rad_Tania_Lab2Context _context;

        public DetailsModel(Rad_Tania_Lab2.Data.Rad_Tania_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
           .Include(b => b.Publisher)
           .Include(b => b.Author)
           .Include(b => b.BookCategories).ThenInclude(b => b.Category)
           .AsNoTracking()
           .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
