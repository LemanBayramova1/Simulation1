using Simuloation.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Simuloation.Models
{
    public class Product:BaseEntity
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string Description { get; set; }
        public string GameId { get; set; }
        [Required]
        public Category Category { get; set; }
        [Required]
        public string ImageUrl { get; set; }

    }
}
