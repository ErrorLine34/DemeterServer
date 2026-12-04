using UnitsNet;
using UnitsNet.Units;

namespace Demeter.Server.Models
{
    public class Step
    {
        public required string Text { get; set; }
        public int? DurationMinutes { get; set; }
        public double? Temperature { get; set; }
        public TemperatureUnit? TemperatureUnit { get; set; }

        public Temperature? AsTemperature() =>
            Temperature is null || TemperatureUnit is null
                ? null
                : new Temperature(Temperature.Value, TemperatureUnit.Value);
    }
}