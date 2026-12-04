using System.ComponentModel.DataAnnotations;

namespace Demeter.Server.Models
{
    public class Recipe
    {
        [MaxLength(100)]
        public required string Name { get; set; }
        [MaxLength(2000)]
        public string? Description { get; set; }
        public List<Ingredient> Ingredients { get; set; } = [];
        public List<Step> Steps { get; set; } = [];
        public Yield? Yield { get; set; }
        public ICollection<RecipeDependency> Dependencies { get; set; } = [];
        public Version Version { get; set; } = new Version(1, 0);
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid RecipeId { get; set; } = Guid.NewGuid();
        public Guid? OriginRecipeId { get; set; }
        public Guid LineageId { get; set; }
        public Guid AuthorId { get; set; }
        public bool IsPublic { get; set; } = false;
    }
}