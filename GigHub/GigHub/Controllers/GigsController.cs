using GigHub.Models;
using GigHub.ViewModels;
using Microsoft.AspNet.Identity;
using System;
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

        [AllowAnonymous]
        public ActionResult Presales()
        {
            var gigs = _context.Gigs
                .Include("Artist")
                .Include("Genre")
                .Where(g => g.HasPresale && g.DateTime >= DateTime.Now)
                .OrderBy(g => g.PresaleStart)
                .AsNoTracking()
                .ToList();
            return View(gigs);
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
            ValidatePresaleFields(viewModel);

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

            ApplyPresale(viewModel, gig);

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
                Genre = gig.GenreId,
                HasPresale = gig.HasPresale,
                PresalePrice = gig.PresalePrice,
                PresaleStart = gig.PresaleStart?.ToString("d MMM yyyy", CultureInfo.InvariantCulture),
                PresaleEnd = gig.PresaleEnd?.ToString("d MMM yyyy", CultureInfo.InvariantCulture)
            };

            return View("GigForm", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GigFormViewModel viewModel)
        {
            ValidatePresaleFields(viewModel);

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

            ApplyPresale(viewModel, gig);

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

        private void ValidatePresaleFields(GigFormViewModel viewModel)
        {
            if (!viewModel.HasPresale)
                return;

            if (!viewModel.PresalePrice.HasValue || viewModel.PresalePrice <= 0)
                ModelState.AddModelError("PresalePrice", "Presale price is required.");

            DateTime start, end;
            bool startOk = !string.IsNullOrWhiteSpace(viewModel.PresaleStart) &&
                DateTime.TryParseExact(viewModel.PresaleStart, "d MMM yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out start);
            bool endOk = !string.IsNullOrWhiteSpace(viewModel.PresaleEnd) &&
                DateTime.TryParseExact(viewModel.PresaleEnd, "d MMM yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out end);

            if (!startOk)
                ModelState.AddModelError("PresaleStart", "Presale start date is required (eg 26 Jun 2017).");
            if (!endOk)
                ModelState.AddModelError("PresaleEnd", "Presale end date is required (eg 26 Jun 2017).");

            if (startOk && endOk)
            {
                if (start >= end)
                    ModelState.AddModelError("PresaleEnd", "Presale must close after it opens.");

                DateTime gigDateTime;
                if (DateTime.TryParseExact(
                    string.Format("{0} {1}", viewModel.Date, viewModel.Time),
                    "d MMM yyyy HH:mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out gigDateTime) && end.Date >= gigDateTime.Date)
                {
                    ModelState.AddModelError("PresaleEnd", "Presale must close before the gig date.");
                }
            }
        }

        private static void ApplyPresale(GigFormViewModel viewModel, Gig gig)
        {
            if (viewModel.HasPresale)
            {
                gig.HasPresale = true;
                gig.PresalePrice = viewModel.PresalePrice;
                gig.PresaleStart = DateTime.ParseExact(viewModel.PresaleStart,
                    "d MMM yyyy", CultureInfo.InvariantCulture);
                gig.PresaleEnd = DateTime.ParseExact(viewModel.PresaleEnd,
                    "d MMM yyyy", CultureInfo.InvariantCulture);
            }
            else
            {
                gig.HasPresale = false;
                gig.PresalePrice = null;
                gig.PresaleStart = null;
                gig.PresaleEnd = null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _context.Dispose();
            base.Dispose(disposing);
        }
    }
}
