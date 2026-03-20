using HelloAlpine.DTO;
using HelloAlpine.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HelloAlpine.Controllers
{

    public class TodosController : Controller
    {
        private readonly AppDbContext _db;

        public TodosController(AppDbContext db)
        {
            _db = db;
        }

        // Page
        public IActionResult Index()
        {
            return View();
        }

        // Get all todos
        [HttpGet]
        public IActionResult List()
        {
            var todos = _db.Todos
                .OrderBy(t => t.Id)
                .ToList();

            return Json(todos);
        }

        // Add todo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add([FromBody] AddTodoDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var todo = new Todo { Title = request.Title.Trim() };
            _db.Todos.Add(todo);
            _db.SaveChanges();

            return Json(todo);
        }

        // Delete todo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromBody] int id)
        {
            var todo = _db.Todos.Find(id);
            if (todo == null)
                return NotFound();

            _db.Todos.Remove(todo);
            _db.SaveChanges();

            return Ok();
        }
    }
}
