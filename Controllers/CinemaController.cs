using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie_Project.DataAccess;
using Movie_Project.Models;

namespace Movie_Project.Controllers
{
    public class CinemaController : Controller
    {
        private ApplicationDbContext Db = new();

        public IActionResult Index()
        {
            var Cinema = Db.Cinemas.AsNoTracking().AsQueryable();
            return View(Cinema.AsEnumerable());
        }
        [HttpGet]
        public IActionResult New()
        {
            return View();
        }
        [HttpPost]
        public IActionResult New(Cinema Cinema, IFormFile img)
        {
            if (img is not null && img.Length > 0)
            {
                var imgName = Guid.NewGuid().ToString() + Path.GetExtension(img.FileName);
                var imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//assets//TaskImages", imgName);


                using (var stream = System.IO.File.Create(imgPath))
                {
                    img.CopyTo(stream);

                }

                Cinema.MainImage = imgName;
            }


            Db.Cinemas.Add(Cinema);
            Db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var Cinema = Db.Cinemas.Find(id);
            if (Cinema == null)
            {
                return NotFound();
            }

            return View(Cinema);
        }
        [HttpPost]
        public IActionResult Edit(Cinema Cinema, IFormFile img)
        {
            var cinemaInDB = Db.Cinemas.AsNoTracking().FirstOrDefault(e => e.Id == Cinema.Id);
            if (img is not null)
            {
                if (img.Length > 0)
                {
                    var imgName = Guid.NewGuid().ToString() + Path.GetExtension(img.FileName);
                    var imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//assets//TaskImages", imgName);


                    using (var stream = System.IO.File.Create(imgPath))
                    {
                        img.CopyTo(stream);

                    }

                    Cinema.MainImage = imgName;
                }

            }
            else
            {
                Cinema.MainImage = cinemaInDB.MainImage;

            }


            Db.Cinemas.Update(Cinema);
            Db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var Cinema = Db.Cinemas.Find(id);
            if (Cinema == null)
            {
                return NotFound();
            }

            Db.Cinemas.Remove(Cinema);
            Db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
