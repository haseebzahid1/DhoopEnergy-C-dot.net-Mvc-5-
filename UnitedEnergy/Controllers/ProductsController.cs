using System.Web.Mvc;

namespace UnitedEnergy.Controllers
{
    public class ProductsController : Controller
    {
        public ActionResult Inverters()
        {
            return View();
        }

        public ActionResult Batteries()
        {
            return View();
        }

        public ActionResult EvChargers()
        {
            return View();
        }

        /// <summary>Voltage, breakers and wires.</summary>
        public ActionResult Wiring()
        {
            return View();
        }
    }
}
