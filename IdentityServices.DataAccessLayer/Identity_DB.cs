using IdentityServices.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdentityServices.DataAccessLayer
{
    public class Identity_DB : DbContext
    {
        public Identity_DB(DbContextOptions<Identity_DB> db) : base(db)
        {

        }
        public DbSet<User> User { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
    .Property(u => u.Id)
    .ValueGeneratedOnAdd();
        }


    }
}
