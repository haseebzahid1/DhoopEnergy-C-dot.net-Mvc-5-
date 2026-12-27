using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace UnitedEnergy.Helpers
{
    /// <summary>Company details shown on every page. Change them in Web.config, appSettings.</summary>
    public static class SiteInfo
    {
        public static string CompanyName => Read("CompanyName");
        public static string Phone => Read("Phone");
        public static string Email => Read("Email");
        public static string Address => Read("Address");
        public static string LicenceNumber => Read("LicenceNumber");

        /// <summary>False until Web.config has at least one way to reach us.</summary>
        public static bool HasContactDetails => Phone + WhatsAppLink + Email + Address != "";

        /// <summary>The phone number as a link target, for example tel:03001234567.</summary>
        public static string PhoneLink => "tel:" + new string(Phone.Where(c => char.IsDigit(c) || c == '+').ToArray());

        /// <summary>Opens a WhatsApp chat. Empty when Web.config has no WhatsApp number.</summary>
        public static string WhatsAppLink
        {
            get
            {
                var digits = new string(Read("WhatsApp").Where(char.IsDigit).ToArray());
                return digits == "" ? "" : "https://wa.me/" + digits;
            }
        }

        /// <summary>Only the social pages that have an address in Web.config.</summary>
        public static IEnumerable<KeyValuePair<string, string>> SocialLinks =>
            new[] { "Facebook", "Instagram", "YouTube" }
                .Select(name => new KeyValuePair<string, string>(name, Read(name)))
                .Where(link => link.Value != "");

        private static string Read(string key)
        {
            return ConfigurationManager.AppSettings["Site:" + key] ?? "";
        }
    }
}
