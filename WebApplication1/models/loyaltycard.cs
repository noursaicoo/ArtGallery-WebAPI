using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.models
{

    [Index(nameof(CardNumber),IsUnique =true)]

    public class loyaltycard
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string CardNumber { get; set; }

        public decimal balance { get; set; }

        public customer customer { get; set; }

        [ForeignKey("Id")]

        public int customerId { get; set; } 
    }
}
