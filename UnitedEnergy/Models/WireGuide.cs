using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitedEnergy.Models
{
    /// <summary>
    /// Copper cable in conduit. Amps and voltage drop are from BS 7671 tables 4D1A and 4D1B (method B),
    /// the British standard that Pakistani cable makers also work to.
    /// </summary>
    public class CableSize
    {
        /// <summary>The tables assume 30 °C air. This is their factor for 45 °C, for a Pakistani summer.</summary>
        private const double HotWeatherFactor = 0.79;

        public static readonly CableSize[] All =
        {
            new CableSize(1.5, "3/.029", 17.5, 15.5, 29, 25),
            new CableSize(2.5, "7/.029", 24, 21, 18, 15),
            new CableSize(4, "7/.036", 32, 28, 11, 9.5),
            new CableSize(6, "7/.044", 41, 36, 7.3, 6.4),
            new CableSize(10, "7/.052", 57, 50, 4.4, 3.8),
            new CableSize(16, "7/.064", 76, 68, 2.8, 2.4),
            new CableSize(25, null, 101, 89, 1.8, 1.55),
            new CableSize(35, null, 125, 110, 1.3, 1.1)
        };

        private readonly double _singlePhaseAmps;
        private readonly double _threePhaseAmps;
        private readonly double _singlePhaseDrop;
        private readonly double _threePhaseDrop;

        private CableSize(double mm2, string oldName, double singlePhaseAmps, double threePhaseAmps, double singlePhaseDrop, double threePhaseDrop)
        {
            Mm2 = mm2;
            OldName = oldName;
            _singlePhaseAmps = singlePhaseAmps;
            _threePhaseAmps = threePhaseAmps;
            _singlePhaseDrop = singlePhaseDrop;
            _threePhaseDrop = threePhaseDrop;
        }

        public double Mm2 { get; }

        /// <summary>The nearest size in the inch system that many shops still use, or null.</summary>
        public string OldName { get; }

        public string Name => Mm2 + " mm²";

        /// <summary>The current the cable can carry all day in 45 °C air.</summary>
        public double SafeAmps(bool threePhase)
        {
            return (threePhase ? _threePhaseAmps : _singlePhaseAmps) * HotWeatherFactor;
        }

        /// <summary>Volts lost for each metre of the run.</summary>
        public double VoltsPerMetre(bool threePhase, double amps)
        {
            return (threePhase ? _threePhaseDrop : _singlePhaseDrop) * amps / 1000;
        }

        /// <summary>The thinnest cable that a breaker of this rating still protects.</summary>
        public static CableSize ForBreaker(int breaker)
        {
            return All.First(c => c.SafeAmps(false) >= breaker);
        }
    }

    /// <summary>A cable, and the longest run in metres it suits.</summary>
    public class CableStep
    {
        public string Name { get; set; }
        public int UpTo { get; set; }
    }

    /// <summary>Breakers and cables for one of our system sizes.</summary>
    public class SystemWiring
    {
        private const double Margin = 1.25;
        private const double LargestDrop = 0.02;
        private const int LargestSinglePhaseKw = 10;
        private const int PanelsPerString = 13;
        private const double BatteryVolts = 48;
        private const double BatteryEfficiency = 0.93;

        private static readonly int[] BreakerRatings = { 10, 16, 20, 25, 32, 40, 50, 63, 80, 100, 125, 160, 200, 250 };

        public static readonly SystemWiring[] All = SystemSize.All.Select(s => new SystemWiring(s)).ToArray();

        private SystemWiring(SystemSize size)
        {
            Name = size.Name;
            ThreePhase = size.Kw > LargestSinglePhaseKw;

            var volts = ThreePhase ? 400.0 : 230.0;
            var amps = size.Kw * 1000 / volts / (ThreePhase ? Math.Sqrt(3) : 1);
            Amps = (int)Math.Round(amps);
            Breaker = NextBreaker(amps);
            Strings = (int)Math.Ceiling(size.Panels / (double)PanelsPerString);

            Cables = CableSize.All
                .Where(c => c.SafeAmps(ThreePhase) >= Breaker)
                .Select(c => new CableStep { Name = c.Name, UpTo = (int)(volts * LargestDrop / c.VoltsPerMetre(ThreePhase, amps)) })
                .ToList();

            if (!ThreePhase)
            {
                BatteryBreaker = NextBreaker(size.Kw * 1000 / BatteryVolts / BatteryEfficiency / Margin);
            }
        }

        public string Name { get; }
        public bool ThreePhase { get; }
        public int Amps { get; }
        public int Breaker { get; }
        public int Strings { get; }

        /// <summary>For a 48 V battery. Null for the largest size, which usually has a high-voltage battery.</summary>
        public int? BatteryBreaker { get; }

        public List<CableStep> Cables { get; }

        public string CableFor(int metres)
        {
            var step = Cables.FirstOrDefault(c => c.UpTo >= metres);
            return step == null ? "Ask us" : step.Name;
        }

        private static int NextBreaker(double amps)
        {
            return BreakerRatings.First(r => r >= amps * Margin);
        }
    }

    /// <summary>What a voltage reading at home means. NEPRA allows 5% either side of 230 V.</summary>
    public class VoltageBand
    {
        public static readonly VoltageBand[] All =
        {
            new VoltageBand(169, "bad", "Very low", "Many inverters stop using the grid below about 170 V. Leave ACs and pumps off until it recovers.",
                "Hybrid inverter with a battery, so the home does not depend on the grid",
                "Voltage protector on the grid side",
                "Complaint to your electricity company, with your readings"),
            new VoltageBand(217, "warn", "Low", "This is under the 218 V limit. ACs and pumps draw more current and run hotter.",
                "Hybrid inverter that accepts a wide grid range",
                "Battery for the evening, when voltage usually drops most",
                "Stabiliser for any AC you keep on the grid"),
            new VoltageBand(242, "good", "Normal", "This is inside the limit of 218 to 242 V. Any type of system can work here.",
                "On-grid inverter if you have few power cuts",
                "Hybrid inverter and battery if you have loadshedding",
                "Voltage protector, for the days it is not normal"),
            new VoltageBand(260, "warn", "High", "This is over the 242 V limit. A voltage protector may cut your supply, and an on-grid inverter may stop as well, so you lose solar on a sunny day.",
                "Hybrid inverter with a battery, so the home keeps running when the grid is cut off",
                "Thicker cable from the inverter to the main board, so solar adds less to the voltage",
                "Limit on the power you send out, set in the inverter",
                "Complaint to your electricity company, which can adjust the transformer"),
            new VoltageBand(int.MaxValue, "bad", "Dangerous", "Switch off at the main and call your electricity company. A loose neutral wire can cause this, and it burns out appliances.",
                "Fault repaired first, before any solar work",
                "Voltage protector and surge protector",
                "Hybrid inverter with a battery, once the supply is safe")
        };

        private VoltageBand(int upTo, string level, string title, string text, params string[] suits)
        {
            UpTo = upTo;
            Level = level;
            Title = title;
            Text = text;
            Suits = suits;
        }

        public int UpTo { get; }
        public string Level { get; }
        public string Title { get; }
        public string Text { get; }
        public string[] Suits { get; }

        public static VoltageBand For(int volts)
        {
            return All.First(b => volts <= b.UpTo);
        }
    }
}
