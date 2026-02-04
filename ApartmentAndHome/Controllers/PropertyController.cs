using ApartmentAndHome.Data;
using ApartmentAndHome.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace ApartmentAndHome.Controllers
{
    public class PropertyController : Controller
    {
        // Отримуємо доступ до бази даних через контекст
        ApplicationDbContext db;

        public PropertyController(ApplicationDbContext context)
        { 
            db = context;
        }

        // Показати список об'єктів нерухомості, що належать поточному користувачу
        [HttpGet]
        public IActionResult Index()
        {
            // Фільтруємо об'єкти нерухомості за UserId,
            // щоб показати лише ті, що належать поточному користувачу
            var properties = db.Properties
                .Where(p => p.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier))
                .ToList();
            return View(properties);
        }

        // Показати деталі конкретного об'єкта нерухомості
        [HttpGet]
        public IActionResult Details(int? id)
        {
            // Перевіряємо, чи вказано id, і чи існує об'єкт нерухомості з таким id
            if (id == null) return NotFound();

            // Знаходимо об'єкт нерухомості за id
            var property = db.Properties.Find(id);
            if (property == null) return NotFound();

            return View(property);
        }

        // Показати форму для створення нового об'єкта нерухомості
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Обробити запит на створення нового об'єкта нерухомості
        [HttpPost]
        public IActionResult Create(Property property)
        {
            // Перевіряємо, чи дані валідні
            if (ModelState.IsValid)
            {
                // Встановлюємо UserId для нового об'єкта нерухомості,
                // щоб він належав поточному користувачу
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                property.UserId = userId;
                db.Properties.Add(property);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(property);
        }

        // Показати форму для редагування існуючого об'єкта нерухомості
        public IActionResult Edit(int id)
        {
            // Знаходимо об'єкт нерухомості за id
            var property = db.Properties.Find(id);
            if (property == null) return NotFound();

            // Перевіряємо, чи належить об'єкт нерухомості поточному користувачу
            if (property.UserId != User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                return Forbid();
            }
            return View(property);
        }

        // Обробити запит на редагування існуючого об'єкта нерухомості
        [HttpPost]
        public IActionResult Edit(Property property)
        {
            // Перевіряємо, чи дані валідні
            if (ModelState.IsValid)
            {
                // Встановлюємо UserId для об'єкта нерухомості,
                // щоб він залишався належним поточному користувачу
                property.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                db.Properties.Update(property);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(property);
        }

        // Обробити запит на видалення об'єкта нерухомості
        [HttpPost]
        public IActionResult Delete(int id)
        {
            // Знаходимо об'єкт нерухомості за id
            var property = db.Properties.Find(id);

            // Перевіряємо, чи існує об'єкт нерухомості
            // і чи належить він поточному користувачу
            if (property != null && property.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                db.Properties.Remove(property);
                db.SaveChanges();
            }            
            return RedirectToAction(nameof(Index));
        }



        // POST: Property/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,Name,Address,Price")] Property property)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        await _context.AddAsync(property);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(property);
        //}

        // GET: Property/Edit/5
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null) return NotFound();

        //    var property = await _context.Properties.FindAsync(id);
        //    if (property == null) return NotFound();

        //    return View(property);
        //}

        // POST: Property/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Address,Price")] Property property)
        //{
        //    if (id != property.Id) return NotFound();

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(property);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!await PropertyExists(property.Id))
        //                return NotFound();
        //            else
        //                throw;
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(property);
        //}

        // GET: Property/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null) return NotFound();

        //    var property = await _context.Properties.FindAsync(id);
        //    if (property == null) return NotFound();

        //    return View(property);
        //}

        // POST: Property/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var property = await _context.Properties.FindAsync(id);
        //    if (property != null)
        //    {
        //        _context.Properties.Remove(property);
        //        await _context.SaveChangesAsync();
        //    }
        //    return RedirectToAction(nameof(Index));
        //}


        // Допоміжний метод для перевірки існування об'єкта нерухомості за id
        private async Task<bool> PropertyExists(int id)
        {
            return await db.Properties.AnyAsync(e => e.Id == id);
        }
    }
}
