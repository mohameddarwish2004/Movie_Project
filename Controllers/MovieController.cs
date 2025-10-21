using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie_Project.DataAccess;
using Movie_Project.Models;

namespace Movie_Project.Controllers
{
    public class MovieController : Controller
    {
            private ApplicationDbContext Db = new();

        public IActionResult Index()
        {
            var movies = Db.Movies
                .Include(m => m.Category)
                .Include(m => m.Cinema)
                .AsNoTracking()
                .ToList();

            return View(movies);
        }
        [HttpGet]
        public IActionResult New()
        {
            ViewBag.Categories = Db.Categories.ToList();
            ViewBag.Cinemas = Db.Cinemas.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult New(Movie Movie, IFormFile img)
        {
            if (img != null && img.Length > 0)
            {
                // Ensure directory exists
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "TaskImages");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Build file name and path safely
                var imgName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                var imgPath = Path.Combine(folderPath, imgName);

                // Save file
                using (var stream = new FileStream(imgPath, FileMode.Create))
                {
                    img.CopyTo(stream);
                }

                Movie.MainImage = imgName;
            }

            Db.Movies.Add(Movie);
            Db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = Db.Movies.Find(id);
            if (movie == null)
                return NotFound();

            ViewBag.Categories = Db.Categories.ToList();
            ViewBag.Cinemas = Db.Cinemas.ToList();

            return View(movie);
        }

        [HttpPost]
            public IActionResult Edit(Movie Movie, IFormFile MainImage )
            {
                var movieInDB = Db.Movies.AsNoTracking().FirstOrDefault(e => e.Id == Movie.Id);
                if (MainImage is not null)
                {
                    if (MainImage.Length > 0)
                    {
                        var imgName = Guid.NewGuid().ToString() + Path.GetExtension(MainImage.FileName);
                        var imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//assets//TaskImages", imgName);


                        using (var stream = System.IO.File.Create(imgPath))
                        {
                        MainImage.CopyTo(stream);

                        }

                        Movie.MainImage = imgName;
                    }

                }
                else
                {
                    Movie.MainImage = movieInDB.MainImage;

                }


                Db.Movies.Update(Movie);
                Db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            public IActionResult Delete(int id)
            {
                var Movie = Db.Movies.Find(id);
                if (Movie == null)
                {
                    return NotFound();
                }

                Db.Movies.Remove(Movie);
                Db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
        }
    }