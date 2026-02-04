//using ApartmentAndHome.Data;
//using ApartmentAndHome.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;

//namespace ApartmentAndHome.Controllers
//{
//    public class AppointmentController : Controller
//    {
//        // Отримуємо доступ до бази даних через контекст
//        ApplicationDbContext db;

//        public AppointmentController(ApplicationDbContext context)
//        {
//            db = context;
//        }

//        // Початкова сторінка для зустрічей
//        public IActionResult Index()
//        {
//            return View();
//        }

//        public IActionResult Create()
//        {
//            ViewBag.Clients = new SelectList(db.Clients, "Id", "Name");
//            ViewBag.Properties = new SelectList(db.Properties, "Id", "Title"); // або інша назва
//            return View(new Appointment());
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Create(Appointment appointment)
//        {
//            if (ModelState.IsValid)
//            {
//                db.Add(appointment);
//                db.SaveChanges();
//                return RedirectToAction(nameof(Appointments), new { propertyId = appointment.PropertyId });
//            }
//            ViewBag.Clients = new SelectList(db.Clients, "Id", "Name", appointment.ClientId);
//            ViewBag.Properties = new SelectList(db.Properties, "Id", "Title", appointment.PropertyId);
//            return View(appointment);
//        }

//        // Показати список зустрічей для конкретного об'єкта нерухомості
//        [HttpGet]
//        public IActionResult Appointments(int propertyId)
//        {
//            // Отримуємо список зустрічей для конкретного об'єкта нерухомості
//            // з бази даних і передаємо його у вигляд
//            var appointments = db.Appointments.Where(a => a.PropertyId == propertyId).ToList();
//            return View(appointments);
//        }

//        // Показати список угод для конкретного об'єкта нерухомості
//        [HttpGet]
//        public IActionResult Deal(int propertyId)
//        {
//            // Отримуємо список угод для конкретного об'єкта нерухомості
//            // з бази даних і передаємо його у вигляд
//            var deals = db.Deals.Where(d => d.PropertyId == propertyId).ToList();
//            return View(deals);
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ApartmentAndHome.Data; // простір імен для ApplicationDbContext
using ApartmentAndHome.Models;

namespace ApartmentAndHome.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Список усіх зустрічей
        public IActionResult Index()
        {
            var appointments = _context.Appointments
                .Include(a => a.Client)
                .Include(a => a.Property)
                .ToList();

            return View(appointments);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewBag.Clients = new SelectList(_context.Clients, "Id", "Name");
            ViewBag.Properties = new SelectList(_context.Properties, "Id", "Title");
            return View(new Appointment());
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(appointment);
                _context.SaveChanges();

                // Якщо PropertyId задано – редірект на список зустрічей для цієї нерухомості
                if (appointment.PropertyId.HasValue)
                {
                    return RedirectToAction(nameof(Appointments), new { propertyId = appointment.PropertyId.Value });
                }

                // Інакше повертаємося на загальний список
                return RedirectToAction(nameof(Index));
            }

            // Якщо модель невалідна – знову заповнюємо ViewBag
            ViewBag.Clients = new SelectList(_context.Clients, "Id", "Name", appointment.ClientId);
            ViewBag.Properties = new SelectList(_context.Properties, "Id", "Title", appointment.PropertyId);
            return View(appointment);
        }

        // Список зустрічей для конкретного об'єкта нерухомості
        [HttpGet]
        public IActionResult Appointments(int propertyId)
        {
            var appointments = _context.Appointments
                .Include(a => a.Client)
                .Include(a => a.Property)
                .Where(a => a.PropertyId == propertyId)
                .ToList();

            return View(appointments);
        }

        // Список угод для конкретного об'єкта нерухомості
        [HttpGet]
        public IActionResult Deal(int propertyId)
        {
            var deals = _context.Deals
                .Where(d => d.PropertyId == propertyId)
                .ToList();

            return View(deals);
        }
    }
}
