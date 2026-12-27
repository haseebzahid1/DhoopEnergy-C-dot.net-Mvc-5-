using System;

namespace UnitedEnergy.Models
{
    /// <summary>
    /// The system sizes we offer. The figures are planning estimates for Pakistan: 3.5 to 4.5 units (kWh)
    /// a day for each kW, 585 W panels, and 32 square feet of roof a panel with the gaps between rows.
    /// </summary>
    public class SystemSize
    {
        private const double LowUnitsPerKw = 3.5;
        private const double HighUnitsPerKw = 4.5;
        private const int DaysInMonth = 30;
        private const double PanelKw = 0.585;
        private const int SquareFeetPerPanel = 32;

        public static readonly SystemSize[] All =
        {
            new SystemSize(5, "Smaller homes", "Fans and lights", "Fridge and TV", "1 inverter AC"),
            new SystemSize(7, "Most family homes", "The usual appliances", "Water pump", "2 inverter ACs"),
            new SystemSize(10, "Larger homes", "The usual appliances", "Someone home all day", "3 or 4 inverter ACs"),
            new SystemSize(15, "High use and EVs", "Several inverter ACs", "An electric car", "A large battery to fill")
        };

        private SystemSize(int kw, string suits, params string[] runs)
        {
            Kw = kw;
            Suits = suits;
            Runs = runs;
        }

        public int Kw { get; }
        public string Suits { get; }
        
        /// <summary>What the size can cover, for the ticks on its card.</summary>
        public string[] Runs { get; }


        public string Name => Kw + " kW";
        public int LowMonthlyUnits => RoundToTen(Kw * LowUnitsPerKw * DaysInMonth);
        public int HighMonthlyUnits => RoundToTen(Kw * HighUnitsPerKw * DaysInMonth);
        public int Panels => (int)Math.Ceiling(Kw / PanelKw);
        public int RoofArea => RoundToTen(Panels * SquareFeetPerPanel);

        private static int RoundToTen(double value)
        {
            return (int)Math.Round(value / 10, MidpointRounding.AwayFromZero) * 10;
        }
    }
}
