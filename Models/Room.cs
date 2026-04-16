using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Room
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        public string BuildingCode { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0")]
        public int Capacity { get; set; }
        
        public int Floor { get; set; }
        public bool HasProjector { get; set; }
        public bool IsActive { get; set; }
    }
}