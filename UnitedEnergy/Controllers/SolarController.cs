using System.Web.Mvc;
using UnitedEnergy.Models;
using UnitedEnergy.Repository.Interface;
using UnitedEnergy.ViewModels;

namespace UnitedEnergy.Controllers
{
    public class SolarController : EnquiryControllerBase
    {
        private const string SolarPanels = "Solar panels";

        private readonly IQuoteRepository _quoteRepository;

        public SolarController(IQuoteRepository quoteRepository)
        {
            _quoteRepository = quoteRepository;
        }

        public ActionResult Residential()
        {
            return View();
        }

        public ActionResult Commercial()
        {
            return View();
        }

        /// <summary>The Buy Your System page. It opens with the given panel brand selected.</summary>
        [HttpGet]
        public ActionResult Buy(string panel)
        {
            var model = new QuoteViewModel
            {
                Panel = panel,
                Size = SystemSize.All[1].Name,
                Quantity = 1
            };
            KeepSystemChoices(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Buy(QuoteViewModel model)
        {
            KeepSystemChoices(model);
            return SaveQuote(_quoteRepository, model);
        }

        /// <summary>A system on this page always has panels, and a brand is always selected.</summary>
        private static void KeepSystemChoices(QuoteViewModel model)
        {
            model.KeepKnownChoices();
            model.Panel = model.Panel ?? QuoteViewModel.PanelChoices[0];
            if (!model.Services.Contains(SolarPanels))
            {
                model.Services.Insert(0, SolarPanels);
            }
        }
    }
}
