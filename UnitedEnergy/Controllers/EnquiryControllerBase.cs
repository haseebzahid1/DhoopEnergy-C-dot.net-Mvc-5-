using System;
using System.Data;
using System.Diagnostics;
using System.Web.Mvc;
using UnitedEnergy.Repository.Interface;
using UnitedEnergy.ViewModels;

namespace UnitedEnergy.Controllers
{
    /// <summary>Shared by the pages that have an enquiry form.</summary>
    public abstract class EnquiryControllerBase : Controller
    {
        /// <summary>Checks a quote form and saves it, or shows it again with what is missing.</summary>
        protected ActionResult SaveQuote(IQuoteRepository quoteRepository, QuoteViewModel model)
        {
            model.KeepKnownChoices();
            if (model.Services.Count == 0)
            {
                ModelState.AddModelError("Services", "Please choose at least one.");
            }
            return ModelState.IsValid ? SaveEnquiry(() => quoteRepository.AddQuote(model.ToQuoteRequest()), model) : View(model);
        }

        /// <summary>
        /// Runs the save, which returns the request number, and goes to the thank-you page.
        /// Shows the form again if the database fails.
        /// </summary>
        protected ActionResult SaveEnquiry(Func<string> save, object model)
        {
            try
            {
                TempData["RequestNo"] = save();
                return RedirectToAction("ThankYou", "Quote");
            }
            catch (DataException ex)
            {
                Trace.TraceError("Enquiry could not be saved: {0}", ex);
                ModelState.AddModelError("", "Sorry, your request could not be sent. Please try again in a few minutes.");
                return View(model);
            }
        }
    }
}
