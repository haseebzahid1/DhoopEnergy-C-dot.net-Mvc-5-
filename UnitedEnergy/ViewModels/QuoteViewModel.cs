using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using UnitedEnergy.Entities;
using UnitedEnergy.Models;

namespace UnitedEnergy.ViewModels
{
    /// <summary>The quote form on the quote page and the Buy Your System page.</summary>
    public class QuoteViewModel
    {
        public const string NotSure = "Not sure yet";
        public const int MaxQuantity = 20;

        public static readonly string[] ServiceChoices =
        {
            "Solar panels", "Battery storage", "EV charger", "Inverter replacement",
            "Maintenance", "Repairs"
        };

        public static readonly string[] PropertyChoices = { "Home", "Business" };

        public static readonly string[] SizeChoices =
            new[] { NotSure }
                .Concat(SystemSize.All.Select(s => s.Name))
                .Concat(new[] { "Larger than " + SystemSize.All.Last().Name })
                .ToArray();

        public static readonly string[] PanelChoices = { "LONGi", "Risen", "Jinko" };

        public static readonly string[] InverterChoices = ProductBrand.Inverters.Select(b => b.Name).ToArray();

        public static readonly string[] PowerBillChoices = { "Under Rs 15,000", "Rs 15,000 to 29,999", "Rs 30,000 to 59,999", "Rs 60,000 or more" };

        public static readonly string[] AirConditionerChoices = { "None", "1", "2", "3", "4 or more" };

        public QuoteViewModel()
        {
            Services = new List<string>();
            PropertyType = PropertyChoices[0];
            Size = NotSure;
        }

        public List<string> Services { get; set; }
        public string PropertyType { get; set; }
        public string Size { get; set; }
        public string Panel { get; set; }
        public string Inverter { get; set; }

        /// <summary>Number of systems. Only Buy Your System asks for it.</summary>
        [Range(1, MaxQuantity, ErrorMessage = "Please enter a quantity from 1 to 20.")]
        public int? Quantity { get; set; }

        /// <summary>The bill for one month in summer. Empty means the visitor is not sure.</summary>
        public string PowerBill { get; set; }
        public string AirConditioners { get; set; }

        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter your email.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email, like name@example.com.")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter your phone number.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Please enter your city.")]
        [StringLength(100)]
        public string City { get; set; }

        /// <summary>The area of the city, for example DHA Phase 5. Saved in the Suburb column.</summary>
        [StringLength(100)]
        public string Suburb { get; set; }

        [StringLength(2000)]
        public string AdditionalInformation { get; set; }

        /// <summary>
        /// Warranties your supplier in Pakistan has confirmed, for example
        /// ["Jinko"] = "12 years product, 30 years performance". Other brands show "Stated in your quote".
        /// </summary>
        private static readonly Dictionary<string, string> PanelWarranties = new Dictionary<string, string>();

        public static string PanelWarranty(string panel)
        {
            string warranty;
            return panel != null && PanelWarranties.TryGetValue(panel, out warranty) ? warranty : "Stated in your quote";
        }

        /// <summary>Drops any choice that is not one of ours, because these values come from the browser.</summary>
        public void KeepKnownChoices()
        {
            Services = ServiceChoices.Intersect(Services ?? new List<string>()).ToList();
            PropertyType = PropertyChoices.Contains(PropertyType) ? PropertyType : PropertyChoices[0];
            Size = SizeChoices.Contains(Size) ? Size : NotSure;
            Panel = PanelChoices.Contains(Panel) ? Panel : null;
            Inverter = InverterChoices.Contains(Inverter) ? Inverter : null;
            PowerBill = PowerBillChoices.Contains(PowerBill) ? PowerBill : null;
            AirConditioners = AirConditionerChoices.Contains(AirConditioners) ? AirConditioners : null;
        }

        public QuoteRequest ToQuoteRequest()
        {
            return new QuoteRequest
            {
                Name = Name,
                Email = Email,
                Phone = Phone,
                City = City,
                Suburb = Suburb,
                PropertyType = PropertyType,
                Services = Services.Any() ? string.Join(", ", Services) : null,
                SystemSize = Size,
                Panel = Panel,
                Inverter = Inverter,
                Quantity = Quantity,
                PowerBill = PowerBill,
                AirConditioners = AirConditioners,
                AdditionalInformation = AdditionalInformation
            };
        }
    }
}
