using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace YourProjectNamespace.Controllers
{
    // ---------- MODELS ----------
    public class Insuree
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }

        [Required]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [Display(Name = "Car Year")]
        public int CarYear { get; set; }

        [Required]
        [Display(Name = "Car Make")]
        public string CarMake { get; set; }

        [Required]
        [Display(Name = "Car Model")]
        public string CarModel { get; set; }

        [Required]
        [Display(Name = "Speeding Tickets")]
        public int SpeedingTickets { get; set; }

        [Display(Name = "DUI?")]
        public bool DUI { get; set; }

        [Display(Name = "Full Coverage?")]
        public bool FullCoverage { get; set; }

        [DataType(DataType.Currency)]
        public decimal Quote { get; set; }
    }

    public class AdminInsureeVM
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public decimal Quote { get; set; }
    }

    // ---------- DB CONTEXT ----------
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Insuree> Insurees { get; set; }
    }

    // ---------- CONTROLLER ----------
    public class InsureeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // -------- Quote Calculator --------
        private decimal CalculateQuote(Insuree i)
        {
            decimal total = 50m; // base $50

            // Age
            var today = DateTime.Today;
            int age = today.Year - i.DateOfBirth.Year;
            if (i.DateOfBirth.Date > today.AddYears(-age)) age--;

            if (age <= 18) total += 100m;
            else if (age <= 25) total += 50m;
            else total += 25m;

            // Car year
            if (i.CarYear < 2000) total += 25m;
            if (i.CarYear > 2015) total += 25m;

            // Make/Model
            if (i.CarMake?.ToLower() == "porsche")
            {
                total += 25m;
                if (i.CarModel?.ToLower() == "911 carrera")
                    total += 25m;
            }

            // Tickets
            total += (i.SpeedingTickets * 10m);

            // DUI
            if (i.DUI) total *= 1.25m;

            // Full coverage
            if (i.FullCoverage) total *= 1.50m;

            return Math.Round(total, 2);
        }

        // -------- Index --------
        public ActionResult Index()
        {
            return View(db.Insurees.ToList());
        }

        // -------- Create --------
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Exclude = "Quote")] Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                insuree.Quote = CalculateQuote(insuree);
                db.Insurees.Add(insuree);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(insuree);
        }

        // -------- Edit --------
        public ActionResult Edit(int id)
        {
            var insuree = db.Insurees.Find(id);
            if (insuree == null) return HttpNotFound();
            return View(insuree);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Exclude = "Quote")] Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                insuree.Quote = CalculateQuote(insuree);
                db.Entry(insuree).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(insuree);
        }

        // -------- Admin --------
        public ActionResult Admin()
        {
            var data = db.Insurees
                .Select(i => new AdminInsureeVM
                {
                    FirstName = i.FirstName,
                    LastName = i.LastName,
                    EmailAddress = i.EmailAddress,
                    Quote = i.Quote
                })
                .ToList();

            return View(data);
        }
    }
}
