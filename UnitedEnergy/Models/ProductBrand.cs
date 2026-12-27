namespace UnitedEnergy.Models
{
    /// <summary>
    /// Inverter and battery brands on sale in Pakistan, from dealer price lists read in December 2026.
    /// Add or remove a line here and the product pages and both quote forms follow.
    /// </summary>
    public class ProductBrand
    {
        private const string Hybrid = "Hybrid";
        private const string OnGrid = "On-grid";
        private const string OffGrid = "Off-grid";
        private const string Lithium = "Lithium";
        private const string Tubular = "Tubular";

        public static readonly string[] InverterTypes = { Hybrid, OnGrid, OffGrid };
        public static readonly string[] BatteryTypes = { Lithium, Tubular };

        public static readonly ProductBrand[] Inverters =
        {
            new ProductBrand("Inverex", "The Nitrox range is hybrid, and pairs with Inverex lithium batteries.", Hybrid),
            new ProductBrand("Knox", "Hybrid ranges named Argon, Xenon and Krypton.", Hybrid),
            new ProductBrand("Growatt", "MIN for on-grid homes, SPH for hybrid, and SPF for homes that run mostly off the grid.", Hybrid, OnGrid, OffGrid),
            new ProductBrand("Solis", "On-grid models for homes and factories, and the S5 and S6 hybrids.", Hybrid, OnGrid),
            new ProductBrand("Huawei", "The SUN2000 range. For storage it uses Huawei's own LUNA2000 battery.", Hybrid, OnGrid),
            new ProductBrand("Sungrow", "SG models for on-grid, SH models for hybrid. Often used for larger three-phase sites.", Hybrid, OnGrid),
            new ProductBrand("GoodWe", "The ES and ET hybrid ranges, made to switch to backup quickly when the grid fails.", Hybrid, OnGrid),
            new ProductBrand("Fox ESS", "A newer name in Pakistan, with home hybrids from about 5 kW.", Hybrid),
            new ProductBrand("SolaX", "X3-Hybrid for three-phase homes, with its own T-BAT battery.", Hybrid),
            new ProductBrand("Fronus", "Hybrid ranges named Platinum and Infini, and its own Titan lithium battery.", Hybrid),
            new ProductBrand("Crown Micro", "Elegance and Falcon hybrids. Crown also sells the Elektra lithium battery.", Hybrid),
            new ProductBrand("MaxPower", "Smaller Sunbridge models from about 3 kW, for homes with long power cuts.", Hybrid, OffGrid),
            new ProductBrand("SolarMax", "Hybrids such as the 6 kW Solon.", Hybrid),
            new ProductBrand("Itel", "Hybrids from about 4 to 12 kW.", Hybrid),
            new ProductBrand("Tesla", "Hybrids such as the 6 kW HLE.", Hybrid),
            new ProductBrand("Primax", "Hybrid models, usually brought in to order.", Hybrid),
            new ProductBrand("Luminey", "Hybrid models, with batteries under the same name.", Hybrid),
            new ProductBrand("K-Star", "Hybrid models for homes.", Hybrid),
            new ProductBrand("SAJ", "Compact wall-mounted units for home rooftop systems.", OnGrid),
            new ProductBrand("SMA", "German-designed string inverters in a slim metal case.", OnGrid)
        };

        public static readonly ProductBrand[] Batteries =
        {
            new ProductBrand("Pylontech", "Stackable 48 V modules, such as the US3000C and US5000.", Lithium),
            new ProductBrand("Dyness", "5 kWh modules such as the DL5.0C, and larger 10 kWh units.", Lithium),
            new ProductBrand("Inverex", "Powerwall units of about 5 and 10 kWh, made for Nitrox inverters.", Lithium),
            new ProductBrand("Knox", "Wall-mounted 5 kWh units with a small display.", Lithium),
            new ProductBrand("Narada", "48 V units of about 5 and 10 kWh.", Lithium),
            new ProductBrand("Huawei", "LUNA2000 in 5 kWh steps. It works only with Huawei inverters.", Lithium),
            new ProductBrand("BYD", "High-voltage HVS and HVM stacks for larger homes.", Lithium),
            new ProductBrand("Deye", "5 kWh units that can be joined to make a larger bank.", Lithium),
            new ProductBrand("SolaX", "T-BAT, made for SolaX hybrid inverters.", Lithium),
            new ProductBrand("Fronus", "Titan, a 5 kWh unit made for Fronus inverters.", Lithium),
            new ProductBrand("Crown Elektra", "Boost Lite and Boost Pro, about 5 kWh each.", Lithium),
            new ProductBrand("MaxPower", "48 V units from 2.4 to 10 kWh.", Lithium),
            new ProductBrand("Shoto", "48 V units of about 5 kWh.", Lithium),
            new ProductBrand("Felicity", "51 V units of about 5 and 10 kWh.", Lithium),
            new ProductBrand("Power Square", "5 kWh units.", Lithium),
            new ProductBrand("Volta", "A local battery name that now has a lithium range.", Lithium),
            new ProductBrand("Phoenix", "Tall tubular batteries in the TX series, up to about 230 Ah.", Tubular),
            new ProductBrand("AGS", "Tall tubular batteries for UPS and solar use.", Tubular),
            new ProductBrand("Osaka", "Tubular batteries, sold in most cities.", Tubular),
            new ProductBrand("Exide", "Tubular batteries, sold in most cities.", Tubular)
        };

        private ProductBrand(string name, string text, params string[] types)
        {
            Name = name;
            Text = text;
            Types = types;
        }

        public string Name { get; }
        public string Text { get; }
        public string[] Types { get; }
    }
}
