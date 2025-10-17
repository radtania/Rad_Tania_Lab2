using System.ComponentModel.DataAnnotations.Schema;

namespace Rad_Tania_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        [NotMapped] 
        public string AuthorName => $"{FirstName} {LastName}";

        public ICollection<Book>? Books {  get; set; }
    }
}
