using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ContactList.Models;

namespace ContactList.Data
{
    public class ContactListContext : DbContext
    {
        public ContactListContext (DbContextOptions<ContactListContext> options)
            : base(options)
        {
        }

        public DbSet<ContactList.Models.Contact> Contact { get; set; } = default!;
        public DbSet<ContactList.Models.Category> Category { get; set; } = default!;
        public DbSet<ContactList.Models.Subcategory> Subcategory { get; set; } = default!;
    }
}
