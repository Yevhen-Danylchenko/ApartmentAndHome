using ApartmentAndHome.Data;
using ApartmentAndHome.Models;
using ApartmentAndHome.ViewModels;
//using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApartmentAndHome.Controllers
{
    public class AccountController : Controller
    {

        // Отримуємо доступ до бази даних через контекст
        ApplicationDbContext db;

        public AccountController(ApplicationDbContext context)
        {
            db = context;
        }

        // Початкова сторінка для облікового запису
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Показати форму для створення нового користувача
        [HttpPost]
        public IActionResult Index(User user)
        {
            // Перевіряємо, чи модель є валідною
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Index", "Property");
            }
            return View(user);
        }

        // Показати форму для реєстрації нового користувача
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Обробити запит на реєстрацію нового користувача  
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                // Додаємо нового користувача до бази даних
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Index", "Property");
            }
            return View(user);
        }

        // Показати форму для входу користувача
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Обробити запит на вхід користувача
        [HttpPost]
        public IActionResult Login(string email, string password)//тут помилка немає переходу на Property/Index
        {
            // Перевіряємо, чи існує користувач з вказаним email та паролем
            var existingUser = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (existingUser != null)
            {
                // Користувач знайдений, перенаправляємо на Property/Index
                return RedirectToAction("Index", "Property");
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View();
        }

        // Показати сторінку для клієнтів
        [HttpGet]
        public IActionResult Client()
        {
            return View();
        }

        // Показати сторінку для звітів
        [HttpGet]
        public IActionResult Report()
        {
            return View();
        }

        // Показати сторінку після виходу користувача
        [HttpPost]
        public IActionResult Logout()
        {
            // Perform logout logic here
            return RedirectToAction("Login", "Account");
        }
    }
}
