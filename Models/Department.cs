using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace lab3.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Location { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Manager { get; set; }

        // Navigation property
        public Collection<Student> Students { get; set; } = new Collection<Student>();
    }
}
