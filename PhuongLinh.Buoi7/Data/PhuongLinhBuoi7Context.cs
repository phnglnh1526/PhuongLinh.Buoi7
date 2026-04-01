using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PhuongLinh.Buoi7.Models;

namespace PhuongLinh.Buoi7.Data
{
    public class PhuongLinhBuoi7Context : DbContext
    {
        public PhuongLinhBuoi7Context (DbContextOptions<PhuongLinhBuoi7Context> options)
            : base(options)
        {
        }

        public DbSet<PhuongLinh.Buoi7.Models.Category> Category { get; set; } = default!;
        public DbSet<PhuongLinh.Buoi7.Models.Product> Product { get; set; } = default!;
    }
}
