using System.Web.Mvc;
using UnitedEnergy.Repository.Interface;

namespace UnitedEnergy.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogRepository _blogRepository;

        public BlogController(IBlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }

        public ActionResult Index()
        {
            return View(_blogRepository.GetAll());
        }

        public ActionResult Details(string id)
        {
            var post = _blogRepository.GetBySlug(id);
            if (post == null)
            {
                return RedirectToAction("Index");
            }
            return View(post);
        }
    }
}
