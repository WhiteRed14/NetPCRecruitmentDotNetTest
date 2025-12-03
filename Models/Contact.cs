using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ContactList.Models
{
    // Represents a contact in the contact list system.
    // Email addresses must be unique across all contacts.
    [Index(nameof(Email), IsUnique = true)]
    public class Contact
    {
        public int Id { get; set; }

        // Contact's first name. Required field with length between 1 and 64 characters.
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(64, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 64 characters.")]
        [Display(Name = "Name")]
        public string? Name { get; set; }

        // Contact's last name. Required field with length between 1 and 64 characters.
        [Required(ErrorMessage = "Surname is required.")]
        [StringLength(64, MinimumLength = 1, ErrorMessage = "Surname must be between 1 and 64 characters.")]
        [Display(Name = "Surname")]
        public string? Surname { get; set; }

        // Contact's email address. Must be unique and in a valid email format.
        // Validates standard email format: e-mail@domain.com
        [Required(ErrorMessage = "Email is required.")]
        [StringLength(96, ErrorMessage = "Email cannot exceed 96 characters.")]
        [RegularExpression(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$", 
            ErrorMessage = "Please enter a valid email address (e.g., example@email.com).")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        // Contact's phone number. Must be exactly 9 digits and cannot start with 0.
        // Format: 9 digits, first digit must be 1-9, remaining 8 digits can be 0-9.
        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(9, MinimumLength = 9, ErrorMessage = "Phone number must be exactly 9 digits.")]
        [RegularExpression(@"^[1-9][0-9]{8}$", ErrorMessage = "Phone number must be 9 digits and cannot start with 0.")]
        [Display(Name = "Phone")]
        public string? Phone { get; set; }

        // Category ID for the contact.
        // 1 = "służbowy" (work) - requires SubcategoryId
        // 2 = "prywatny" (private) - no SubcategoryId
        // 3 = "inny" (other) - requires custom SubcategoryId
        [Required(ErrorMessage = "Category is required. Please select a category.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        // Subcategory ID for the contact. Optional, depending on CategoryId.
        // Set to 0 when CategoryId is 2 (private) or when not applicable.
        [Display(Name = "Subcategory")]
        public int SubcategoryId { get; set; }

        // <summary>
        // Contact's birth date. Required field.
        // </summary>
        [Required(ErrorMessage = "Birth date is required.")]
        [Display(Name = "Birth Date")]
        public DateOnly BirthDate { get; set; }

        // Contact's password. Must meet strong password requirements:
        // - At least 12 characters long
        // - Contains at least one uppercase letter (A-Z)
        // - Contains at least one lowercase letter (a-z)
        // - Contains at least one digit (0-9)
        // - Contains at least one special character (!@#$%^&*()_+-=[]{}|;:'",.<>?/~`)
        // Example: "MyPassword123!", "SecurePass2024@"
        [Required(ErrorMessage = "Password is required.")]
        [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*()_+\-=\[\]{}|;:'"",.<>?/~`]).{12,}$", 
            ErrorMessage = "Password must be at least 12 characters and contain uppercase, lowercase letters, numbers, and at least one special character.")]
        [Display(Name = "Password")]
        public string? Password { get; set; }
    }
}
