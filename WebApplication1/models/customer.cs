using System.ComponentModel.DataAnnotations;

namespace WebApplication1.models
{
    public class customer
    {

        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string phone {  get; set; }

        public loyaltycard loyaltycard { get; set; }

        public List<artpieces> artpieces { get; set; } = new List<artpieces>();

    }
}
