using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CRUDDEMO.Model;

namespace CRUDDEMO.Data
{
    public class CRUDDEMOContext : DbContext
    {
        public CRUDDEMOContext (DbContextOptions<CRUDDEMOContext> options)
            : base(options)
        {
        }

        public DbSet<CRUDDEMO.Model.User> User { get; set; } = default!;
    }
}
