using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CRUDDEMO.Data;
using CRUDDEMO.Model;

namespace CRUDDEMO.Pages.Users
{
    public class IndexModel : PageModel
    {
        private readonly CRUDDEMO.Data.CRUDDEMOContext _context;

        public IndexModel(CRUDDEMO.Data.CRUDDEMOContext context)
        {
            _context = context;
        }

        public IList<User> User { get;set; } = default!;

        public async Task OnGetAsync()
        {
            User = await _context.User.ToListAsync();
        }
    }
}
