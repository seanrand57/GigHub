using GigHub.Models;
using GigHub.ViewModels;
using Microsoft.AspNet.Identity;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace GigHub.Controllers
{
    [Authorize]
    public class GigsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GigsController()
        {
            _context = new ApplicationDbContext();
        }

        public ActionResult Mine()
        {
            var userId = User.Identity.GetUserId();
            var gigs = _context.Gigs
                .Include("Genre")
                .Where(g => g.ArtistId == userId)
                .ToList();
            return View(gigs);
        }

        public ActionResult Create()
        {
            var viewModel = new GigFormViewModel
            {
                Heading = "Add a Gig",
                Genres = _context.Genres.ToList()
            };
            return View("GigForm", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GigFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Heading = "Add a Gig";
                viewModel.Genres = _context.Genres.ToList();
                return View("GigForm", viewModel);
            }

            var gig = new Gig
            {
                ArtistId = User.Identity.GetUserId(),
                DateTime = viewModel.GetDateTime(),
                GenreId = viewModel.Genre,
                Venue = viewModel.Venue
            };

            _context.Gigs.Add(gig);
            _context.SaveChanges();

            TempData["Message"] = "Your gig has been added.";
            return RedirectToAction("Mine");
        }

        public ActionResult Edit(int id)
        {
            var userId = User.Identity.GetUserId();
            var gig = _context.Gigs.SingleOrDefault(g => g.Id == id && g.ArtistId == userId);

            if (gig == null)
                return HttpNotFound();

            var viewModel = new GigFormViewModel
            {
                Id = gig.Id,
                Heading = "Edit a Gig",
                Genres = _context.Genres.ToList(),
                Venue = gig.Venue,
                Date = gig.DateTime.ToString("d MMM yyyy", CultureInfo.InvariantCulture),
                Time = gig.DateTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                Genre = gig.GenreId
            };

            return View("GigForm", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GigFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Heading = "Edit a Gig";
                viewModel.Genres = _context.Genres.ToList();
                return View("GigForm", viewModel);
            }

            var userId = User.Identity.GetUserId();
            var gig = _context.Gigs.SingleOrDefault(g => g.Id == viewModel.Id && g.ArtistId == userId);

            if (gig == null)
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);

            gig.Venue = viewModel.Venue;
            gig.DateTime = viewModel.GetDateTime();
            gig.GenreId = viewModel.Genre;

            _context.SaveChanges();

            TempData["Message"] = "Your gig has been updated.";
            return RedirectToAction("Mine");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var userId = User.Identity.GetUserId();
            var gig = _context.Gigs.SingleOrDefault(g => g.Id == id && g.ArtistId == userId);

            if (gig == null)
                return HttpNotFound();

            _context.Gigs.Remove(gig);
            _context.SaveChanges();

            TempData["Message"] = "Your gig has been deleted.";
            return RedirectToAction("Mine");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();
            base.Dispose(disposing);
        }
    }
}
