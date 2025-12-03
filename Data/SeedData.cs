using Microsoft.EntityFrameworkCore;
using ContactList.Models;

namespace ContactList.Data;

public class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new ContactListContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<ContactListContext>>());

        if (context == null || context.Contact == null || context.Category == null || context.Subcategory == null)
        {
            throw new NullReferenceException(
                "Null ContactListContext or one of the Dbsets (Contact/Category/Subcategory)");
        }

        // Clear duplicate categories and subcategories
        RemoveDuplicateCategories(context);
        RemoveDuplicateSubcategories(context);

        // Clear existing data - uncomment 4 lines below to always clear on startup and start with seeded data
        context.Contact.RemoveRange(context.Contact);
        context.Subcategory.RemoveRange(context.Subcategory);
        context.Category.RemoveRange(context.Category);
        context.SaveChanges();

        // Default behavior is to only seed data if the database is completely empty
        if (context.Category.Any() || context.Subcategory.Any() || context.Contact.Any())
        // Check if any data exists in any table
        {
            return; // Database already has data, skip seeding
        }

        // Seed Categories with predetermined IDs - done to ensure compatibility with contact create/edit interfaces
        // CategoryId 1 = "służbowy" (work) - requires SubcategoryId
        // CategoryId 2 = "prywatny" (private) - no SubcategoryId
        // CategoryId 3 = "inny" (other) - requires custom SubcategoryId
        SeedCategoryWithId(context, 1, "służbowy");
        SeedCategoryWithId(context, 2, "prywatny");
        SeedCategoryWithId(context, 3, "inny");

        // Seed Subcategories with predetermined IDs (for CategoryId 1 - work)
        SeedSubcategoryWithId(context, 1, "kierownik");
        SeedSubcategoryWithId(context, 2, "klient");
        SeedSubcategoryWithId(context, 3, "podwykonawca");

        // Seed Contacts with valid data
        // Password requirements: at least 12 characters, must contain uppercase, lowercase, numbers, and at least one special character
        // Using predetermined IDs: CategoryId 1, 2, 3 and SubcategoryId 1, 2, 3
        context.Contact.AddRange(
            new Contact
            {
                Name = "Jan",
                Surname = "Kowalski",
                Email = "j.kowalski@gmail.com",
                Phone = "123456789", // 9 digits, no leading zero
                CategoryId = 1, // służbowy (work) - requires SubcategoryId
                SubcategoryId = 1, // kierownik
                BirthDate = new DateOnly(1972, 12, 12),
                Password = "JanKowalski1972!" // 16 chars: uppercase, lowercase, numbers, special character
            },
            new Contact
            {
                Name = "Anna",
                Surname = "Nowak",
                Email = "a.nowak@outlook.com",
                Phone = "987654321", // 9 digits, no leading zero
                CategoryId = 2, // prywatny (private) - no SubcategoryId
                SubcategoryId = 0, // No subcategory for private
                BirthDate = new DateOnly(1985, 5, 20),
                Password = "AnnaNowak1985@" // 15 chars: uppercase, lowercase, numbers, special character
            },
            new Contact
            {
                Name = "Piotr",
                Surname = "Wiśniewski",
                Email = "piotr.wisniewski@company.pl",
                Phone = "555123456", // 9 digits, no leading zero
                CategoryId = 1, // służbowy (work) - requires SubcategoryId
                SubcategoryId = 2, // klient
                BirthDate = new DateOnly(1990, 8, 15),
                Password = "PiotrWisniewski90#" // 19 chars: uppercase, lowercase, numbers, special character
            },
            new Contact
            {
                Name = "Maria",
                Surname = "Wójcik",
                Email = "maria.wojcik@yahoo.com",
                Phone = "444789012", // 9 digits, no leading zero
                CategoryId = 1, // służbowy (work) - requires SubcategoryId
                SubcategoryId = 3, // podwykonawca
                BirthDate = new DateOnly(1988, 3, 7),
                Password = "MariaWojcik1988$" // 16 chars: uppercase, lowercase, numbers, special character
            },
            new Contact
            {
                Name = "Tomasz",
                Surname = "Kowalczyk",
                Email = "t.kowalczyk@business.com",
                Phone = "333456789", // 9 digits, no leading zero
                CategoryId = 2, // prywatny (private) - no SubcategoryId
                SubcategoryId = 0, // No subcategory for private
                BirthDate = new DateOnly(1975, 11, 30),
                Password = "TomaszKowalczyk75%" // 19 chars: uppercase, lowercase, numbers, special character
            });

        context.SaveChanges();
    }

    // Removes duplicate categories by Name (case-insensitive comparison).
    // Keeps the category with the lowest Id and updates all contacts to reference it.
    private static void RemoveDuplicateCategories(ContactListContext context)
    {
        // Load all categories into memory first to avoid EF Core translation issues
        var allCategories = context.Category.ToList();
        
        var duplicateCategories = allCategories
            .GroupBy(c => c.Name.ToLower())
            .Where(g => g.Count() > 1)
            .ToList();

        foreach (var group in duplicateCategories)
        {
            // Keep the category with the lowest Id
            var categoriesToKeep = group.OrderBy(c => c.Id).First();
            var categoriesToRemove = group.Where(c => c.Id != categoriesToKeep.Id).ToList();

            // Update all contacts that reference duplicate categories to use the kept category
            foreach (var duplicateCategory in categoriesToRemove)
            {
                var contactsToUpdate = context.Contact
                    .Where(contact => contact.CategoryId == duplicateCategory.Id)
                    .ToList();

                foreach (var contact in contactsToUpdate)
                {
                    contact.CategoryId = categoriesToKeep.Id;
                }

                // Remove the duplicate category
                context.Category.Remove(duplicateCategory);
            }
        }

        if (duplicateCategories.Any())
        {
            context.SaveChanges();
        }
    }

    // Removes duplicate subcategories by Name (case-insensitive comparison).
    // Keeps the subcategory with the lowest Id and updates all contacts to reference it.
    private static void RemoveDuplicateSubcategories(ContactListContext context)
    {
        // Load all subcategories into memory first to avoid EF Core translation issues
        var allSubcategories = context.Subcategory.ToList();
        
        var duplicateSubcategories = allSubcategories
            .GroupBy(s => s.Name.ToLower())
            .Where(g => g.Count() > 1)
            .ToList();

        foreach (var group in duplicateSubcategories)
        {
            // Keep the subcategory with the lowest Id
            var subcategoryToKeep = group.OrderBy(s => s.Id).First();
            var subcategoriesToRemove = group.Where(s => s.Id != subcategoryToKeep.Id).ToList();

            // Update all contacts that reference duplicate subcategories to use the kept subcategory
            foreach (var duplicateSubcategory in subcategoriesToRemove)
            {
                var contactsToUpdate = context.Contact
                    .Where(contact => contact.SubcategoryId == duplicateSubcategory.Id)
                    .ToList();

                foreach (var contact in contactsToUpdate)
                {
                    contact.SubcategoryId = subcategoryToKeep.Id;
                }

                // Remove the duplicate subcategory
                context.Subcategory.Remove(duplicateSubcategory);
            }
        }

        if (duplicateSubcategories.Any())
        {
            context.SaveChanges();
        }
    }

    // Seeds a category with a predetermined ID if it doesn't already exist.
    // Uses IDENTITY_INSERT to ensure the category gets the exact ID specified.
    private static void SeedCategoryWithId(ContactListContext context, int id, string name)
    {
        // Check if category with this ID already exists
        if (context.Category.Any(c => c.Id == id))
        {
            // Update the name if it's different (case-insensitive)
            var existingCategory = context.Category.First(c => c.Id == id);
            if (!existingCategory.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                existingCategory.Name = name;
                context.SaveChanges();
            }
            return;
        }

        // Check if a category with this name exists (case-insensitive)
        var categoryByName = context.Category.FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
        if (categoryByName != null)
        {
            // If found by name but different ID, we need to handle this
            // For now, we'll update the existing one's ID is not possible, so we'll skip
            // The duplicate removal logic will handle this
            return;
        }

        // Insert category with explicit ID using IDENTITY_INSERT
        context.Database.ExecuteSqlRaw(
            $"SET IDENTITY_INSERT Category ON; " +
            $"INSERT INTO Category (Id, Name) VALUES ({id}, N'{name.Replace("'", "''")}'); " +
            $"SET IDENTITY_INSERT Category OFF;");
    }

    // Seeds a subcategory with a predetermined ID if it doesn't already exist.
    // Uses IDENTITY_INSERT to ensure the subcategory gets the exact ID specified.
    private static void SeedSubcategoryWithId(ContactListContext context, int id, string name)
    {
        // Check if subcategory with this ID already exists
        if (context.Subcategory.Any(s => s.Id == id))
        {
            // Update the name if it's different (case-insensitive)
            var existingSubcategory = context.Subcategory.First(s => s.Id == id);
            if (!existingSubcategory.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                existingSubcategory.Name = name;
                context.SaveChanges();
            }
            return;
        }

        // Check if a subcategory with this name exists (case-insensitive)
        var subcategoryByName = context.Subcategory.FirstOrDefault(s => s.Name.ToLower() == name.ToLower());
        if (subcategoryByName != null)
        {
            // If found by name but different ID, we need to handle this
            // The duplicate removal logic will handle this
            return;
        }

        // Insert subcategory with explicit ID using IDENTITY_INSERT
        context.Database.ExecuteSqlRaw(
            $"SET IDENTITY_INSERT Subcategory ON; " +
            $"INSERT INTO Subcategory (Id, Name) VALUES ({id}, N'{name.Replace("'", "''")}'); " +
            $"SET IDENTITY_INSERT Subcategory OFF;");
    }
}