using UnitsNet;

namespace Demeter.Server.Models
{
    public enum YieldKind { Servings, Pieces, Weight, Volume }

    public class Yield
    {
        public required YieldKind Kind { get; set; }
        public required Measure Measure { get; set; }

        // Weight convert to a mass, Volume to a volume
        // Servings, Pieces, etc... Have no units
        public bool IsConsistent() => Kind switch
        {
            YieldKind.Weight => Measure.AsQuantity() is Mass,
            YieldKind.Volume => Measure.AsQuantity() is Volume,
            YieldKind.Servings or YieldKind.Pieces => Measure.Unit is null,
            _ => false
        };
    }
}