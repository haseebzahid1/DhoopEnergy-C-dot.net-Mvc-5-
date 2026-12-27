using System.Linq;
using System.Web.Mvc;
using UnitedEnergy.Models;
using UnitedEnergy.Repository.Interface;
using UnitedEnergy.ViewModels;

namespace UnitedEnergy.Controllers
{
    public class QuoteController : EnquiryControllerBase
    {
        private readonly IQuoteRepository _quoteRepository;

        public QuoteController(IQuoteRepository quoteRepository)
        {
            _quoteRepository = quoteRepository;
        }

        /// <summary>Other pages link here with choices already made, for example ?size=7 kW.</summary>
        [HttpGet]
        public ActionResult Index(string[] services, string size, string panel, string inverter, string propertyType, string battery, int? voltage)
        {
            var model = new QuoteViewModel
            {
                Services = (services ?? new string[0]).ToList(),
                Size = size,
                Panel = panel,
                Inverter = inverter,
                PropertyType = propertyType
            };
            model.KeepKnownChoices();

            // These two have no column of their own, so they start the visitor's note.
            if (ProductBrand.Batteries.Any(b => b.Name == battery))
            {
                model.AdditionalInformation = "Battery brand: " + battery;
            }
            else if (voltage >= 100 && voltage <= 400)
            {
                model.AdditionalInformation = "Voltage at home: " + voltage + " V";
            }

            // The form must show the cleaned values above, not the raw query string.
            ModelState.Clear();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(QuoteViewModel model)
        {
            return SaveQuote(_quoteRepository, model);
        }

        public ActionResult ThankYou()
        {
            var requestNo = TempData["RequestNo"] as string;
            if (requestNo == null)
            {
                return RedirectToAction("Index");
            }
            return View((object)requestNo);
        }
    }
}
