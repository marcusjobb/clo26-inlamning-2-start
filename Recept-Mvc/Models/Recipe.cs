using MongoDB.Bson.Serialization.Attributes;

namespace Recept.Models;

/// <summary>
/// Ett recept med ingredienser, kategori, kock och valfri anteckning.
/// </summary>
public class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Servings { get; set; }
    public List<Ingredient> Ingredients { get; set; } = new();

    public int CategoryId { get; set; } 

    [BsonIgnore]
    public Category? Category { get; set; }

    public int ChefId { get; set; }
    [BsonIgnore]
    public Chef? Chef { get; set; }

    public string? Note { get; set; }
}
