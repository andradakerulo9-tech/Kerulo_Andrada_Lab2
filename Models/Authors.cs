using Kerulo_Andrada_Lab2.Models;
using System.ComponentModel.DataAnnotations;

namespace Kerulo_Andrada_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        [Display(Name = "Author Name")]
        public string FullName => FirstName + " " + LastName;

        public ICollection<Book>? Books { get; set; }
    }
}