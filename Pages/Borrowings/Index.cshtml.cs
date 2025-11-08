using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rad_Tania_Lab2.Data;
using Rad_Tania_Lab2.Models;

namespace Rad_Tania_Lab2.Pages.Borrowings
{
    public class IndexModel : PageModel
    {
        private readonly Rad_Tania_Lab2.Data.Rad_Tania_Lab2Context _context;

        public IndexModel(Rad_Tania_Lab2.Data.Rad_Tania_Lab2Context context)
        {
            _context = context;
        }

        public IList<Borrowing> Borrowing { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Borrowing = await _context.Borrowing
                .Include(b => b.Book)
                    .ThenInclude(b => b.Author) //pt a aduce datele referitoare la autor, pt a afisa numele si prenumele autorului
                .Include(b => b.Member).ToListAsync();
        }
    }
}
