using System.Web.Mvc;
using UnitedEnergy.Repository.Interface;
using UnitedEnergy.ViewModels;

namespace UnitedEnergy.Controllers
{
    public class ContactController : EnquiryControllerBase
    {
        private readonly IContactRepository _contactRepository;

        public ContactController(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public ActionResult Index()
        {
            return View(new ContactViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ContactViewModel model)
        {
            return ModelState.IsValid ? SaveEnquiry(() => _contactRepository.AddContact(model.ToContact()), model) : View(model);
        }
    }
}
