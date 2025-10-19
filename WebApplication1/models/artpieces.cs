using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http.HttpResults;

namespace WebApplication1.models
{
    public class artpieces
    {


        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(150)]
        public string Title { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public List<Category> categories { get; set; }

        public customer customer { get; set; }

        [ForeignKey("Id")]
        public int customerId { get; set; }

    }


    public class addArtDto
    {

       
     
        public string Title { get; set; }

       
        public string? Description { get; set; }

       
        public decimal Price { get; set; }

        public List<int> categoriesIds { get; set; }

        
        public int customerId { get; set; }

    }
}
