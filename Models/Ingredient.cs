using System.ComponentModel.DataAnnotations;

namespace Demeter.Server.Models
{
    public class Ingredient
    {
        [MaxLength(100)]
        public required string Name { get; set; }
        public Measure? Measure { get; set; }
        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
}