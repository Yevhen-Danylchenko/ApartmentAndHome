//using ApartmentAndHome.Data;
//using ApartmentAndHome.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace ApartmentAndHome.Controllers
//{
//    public class ClientsController : Controller
//    {
//        // Отримуємо доступ до бази даних через контекст
//        ApplicationDbContext db;

//        public ClientsController(ApplicationDbContext context)
//        {
//            db = context;
//        }

//        // Показати список клієнтів
//        public IActionResult Index()
//        {
//            // Отримуємо список клієнтів з бази даних і передаємо його у вигляд
//            var clients = db.Clients.ToList();
//            return View(clients);
//        }

//        // Показати форму для створення нового клієнта
//        [HttpPost]
//        public IActionResult Index(Client clients)
//        {
//            // Якщо модель валідна, додаємо нового клієнта
//            // до бази даних і зберігаємо зміни
//            if (ModelState.IsValid)
//            {
//                db.Clients.Add(clients);
//                db.SaveChanges();
//                return RedirectToAction("Appointments", new { clientId = clients.Id });
//            }
//            return View(clients);
//        }

//        // Показати форму для створення нового клієнта
//        [HttpGet]
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // Обробити запит на створення нового клієнта
//        [HttpPost]
//        public IActionResult Create(Client client)
//        {
//            // Якщо модель валідна, додаємо нового клієнта
//            // до бази даних і зберігаємо зміни
//            if (ModelState.IsValid)
//            {
//                db.Clients.Add(client);
//                db.SaveChanges();
//                return RedirectToAction("Index");
//            }
//            return View(client);
//        }

//        // Показати список зустрічей для клієнта
//        [HttpGet]
//        public IActionResult Appointments()
//        {
//            // Отримуємо список зустрічей з бази даних і передаємо його у вигляд
//            var appointments = db.Appointments.ToList();
//            return View(appointments);
//        }

//        // Показати форму для створення нової зустрічі
//        [HttpPost]
//        public IActionResult Appointments(Appointment appointment, int clientId)
//        {
//            if (ModelState.IsValid)
//            {
//                // Прив'язуємо зустріч до клієнта за допомогою clientId
//                appointment.ClientId = clientId;
//                db.Appointments.Add(appointment);
//                db.SaveChanges();
//                return RedirectToAction("Deal", "Appointment");
//            }
//            return View(appointment);
//        }

//        // Показати список угод для клієнта
//        [HttpGet]
//        public IActionResult Deal()
//        {
//            // Отримуємо список угод з бази даних і передаємо його у вигляд
//            var deals = db.Deals.ToList();
//            return View(deals);
//        }

//        // Показати форму для створення нової угоди
//        [HttpPost]
//        public IActionResult Deal(Deal deal)
//        {
//            if (ModelState.IsValid)
//            {
//                // Додаємо нову угоду до бази даних і зберігаємо зміни
//                db.Deals.Add(deal);
//                db.SaveChanges();
//                return RedirectToAction("Index", "Clients");
//            }
//            return View(deal);
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ApartmentAndHome.Models;
using ApartmentAndHome.Data;

namespace ApartmentAndHome.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Список клієнтів
        public IActionResult Index()
        {
            var clients = _context.Clients.ToList();
            return View(clients);
        }

        // GET: Create Client
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create Client
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Client client)
        {
            if (ModelState.IsValid)
            {
                _context.Clients.Add(client);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(client);
        }

        // Список зустрічей для клієнта
        [HttpGet]
        public IActionResult Appointments(int clientId)
        {
            var appointments = _context.Appointments
                .Include(a => a.Property)
                .Where(a => a.ClientId == clientId)
                .ToList();

            return View(appointments);
        }

        // POST: Create Appointment для клієнта
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateAppointment(Appointment appointment, int clientId)
        {
            if (ModelState.IsValid)
            {
                appointment.ClientId = clientId;
                _context.Appointments.Add(appointment);
                _context.SaveChanges();
                return RedirectToAction(nameof(Appointments), new { clientId = clientId });
            }
            return View(appointment);
        }

        // Список угод для клієнта
        [HttpGet]
        public IActionResult Deals(int clientId)
        {
            var deals = _context.Deals
                .Where(d => d.ClientId == clientId)
                .ToList();

            return View(deals);
        }

        // POST: Create Deal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateDeal(Deal deal)
        {
            if (ModelState.IsValid)
            {
                _context.Deals.Add(deal);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(deal);
        }
    }
}
