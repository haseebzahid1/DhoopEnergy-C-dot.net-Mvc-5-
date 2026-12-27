using System.Collections.Generic;
using System.Web;

namespace UnitedEnergy.Helpers
{
    /// <summary>Small line icons, drawn in the current text colour.</summary>
    public static class Icons
    {
        private static readonly Dictionary<string, string> Shapes = new Dictionary<string, string>
        {
            ["sun"] = "<circle cx='12' cy='12' r='4'/><path d='M12 3v2M12 19v2M3 12h2M19 12h2M5.600 5.600 7 7M17 17l1.400 1.400M18.400 5.600 17 7M7 17l-1.400 1.400'/>",
            ["battery"] = "<rect x='6' y='5' width='12' height='16' rx='2'/><path d='M10 3h4M12.500 9.500 10.500 13h3l-2 3.500'/>",
            ["plug"] = "<path d='M9 3v5M15 3v5M6.500 8h11v3a5.500 5.500 0 0 1-11 0zM12 16.500V21'/>",
            ["inverter"] = "<rect x='4' y='3.500' width='16' height='14' rx='2'/><path d='M7.500 11q2.200-5 4.500 0t4.500 0M9 17.500V21M15 17.500V21'/>",
            ["drop"] = "<path d='M12 3.500s6 6.600 6 10.700a6 6 0 0 1-12 0C6 10.100 12 3.500 12 3.500z'/><path d='M9.300 14.500a2.800 2.800 0 0 0 2.500 2.700'/>",
            ["wrench"] = "<path d='M20 7.500a5 5 0 0 1-6.700 4.700L7 18.500a2 2 0 0 1-2.800-2.800l6.300-6.300A5 5 0 0 1 16.500 4l-2.800 2.800.6 2.900 2.900.6z'/>",
            ["phone"] = "<path d='M6.5 3.5h3l1.5 4-2 1.5a12 12 0 0 0 6 6l1.500-2 4 1.500v3a2 2 0 0 1-2.200 2A17 17 0 0 1 4.500 5.700a2 2 0 0 1 2-2.200z'/>",
            ["mail"] = "<rect x='3' y='5' width='18' height='14' rx='2'/><path d='m3.500 7 8.500 6 8.500-6'/>",
            ["chat"] = "<path d='M4 20l1.300-4A8 8 0 1 1 8.200 19z'/><path d='M8.500 10.500h7M8.500 13.500h4.500'/>",
            ["pin"] = "<path d='M12 21s7-6.200 7-11.500a7 7 0 0 0-14 0C5 14.800 12 21 12 21z'/><circle cx='12' cy='9.500' r='2.500'/>",
            ["arrow"] = "<path d='M5 12h14M13 6l6 6-6 6'/>",
            ["chevron"] = "<path d='m6 9 6 6 6-6'/>",
            ["check"] = "<path d='m5 12.500 4.500 4.500L19 7.500'/>",
            ["tag"] = "<path d='M12.500 3.500H20a.5.5 0 0 1 .5.5v7.500L12 20a1.500 1.500 0 0 1-2 0l-6-6a1.500 1.500 0 0 1 0-2z'/><circle cx='16' cy='8' r='1.200'/>",
            ["shield"] = "<path d='M12 3l7.500 3v5.500c0 4.500-3.200 7.800-7.500 9.500-4.300-1.700-7.500-5-7.500-9.500V6z'/><path d='m8.800 12 2.300 2.300 4.200-4.300'/>",
            ["file"] = "<path d='M6 3h8l4 4v14H6z'/><path d='M14 3v4h4M9 12.500h6M9 16h6'/>",
            ["clock"] = "<circle cx='12' cy='12' r='8.500'/><path d='M12 7v5l3.500 2'/>"
        };

        public static IHtmlString Icon(string name)
        {
            return new HtmlString("<svg class=\"icon\" viewBox=\"0 0 24 24\" aria-hidden=\"true\" focusable=\"false\">" +
                                  Shapes[name] + "</svg>");
        }
    }
}
