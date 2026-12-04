using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Demeter.Server.Models
{
    [PrimaryKey(nameof(DependentRecipeId), nameof(RequiredRecipeId))]
    public class RecipeDependency
    {
        public Guid DependentRecipeId { get; init; }
        public Guid RequiredRecipeId { get; init; }

        public Measure? Measure { get; set; }
        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
}