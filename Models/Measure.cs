using System.Globalization;
using UnitsNet;

namespace Demeter.Server.Models
{
    public class Measure
    {
        public required double Amount { get; set; }
        public string? Unit { get; set; }   // null for plain counts

        public IQuantity? AsQuantity()
        {
            if (Unit is null) return null;
            var text = $"{Amount.ToString(CultureInfo.InvariantCulture)} {Unit}";
            if (Mass.TryParse(text, CultureInfo.InvariantCulture, out var mass)) return mass;
            if (Volume.TryParse(text, CultureInfo.InvariantCulture, out var volume)) return volume;
            return null;   // cans, pinch, etc
        }
    }
}