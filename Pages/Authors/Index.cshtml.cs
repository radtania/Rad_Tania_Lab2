using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rad_Tania_Lab2.Data;
using Rad_Tania_Lab2.Models;

namespace Rad_Tania_Lab2.Pages.Authors
{
    public class IndexModel : PageModel
    {
        private readonly Rad_Tania_Lab2.Data.Rad_Tania_Lab2Context _context;

        public IndexModel(Rad_Tania_Lab2.Data.Rad_Tania_Lab2Context context)
        {
            _context = context;
        }

        public IList<Author> Author { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Author = await _context.Author.ToListAsync();
        }
    }
}
