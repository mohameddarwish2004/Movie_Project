using Microsoft.AspNetCore.Mvc;
using Movie_Project.DataAccess;
using Movie_Project.Models;

namespace Movie_Project.Controllers
{
    public class CategoryController : Controller
    {
        private ApplicationDbContext Db = new();

        public IActionResult Index()
        {
            var category = Db.Categories.AsEnumerable();
            return View(category.AsEnumerable());
        }
        [HttpGet]
        public IActionResult New()
        {
            return View();
        }
        [HttpPost]
        public IActionResult New(Category category)
        {
            Db.Categories.Add(category);
            Db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = Db.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            Db.Categories.Update(category);
            Db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var category = Db.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }

            Db.Categories.Remove(category);
            Db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
