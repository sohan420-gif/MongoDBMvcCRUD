using Microsoft.AspNetCore.Mvc;
using MongoDbMvc.Models;
using MongoDbMvc.MongoDbService;
using MongoDbMvc.MongoDbService.Service;
using System.Diagnostics;

namespace MongoDbMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly AccountService _service;
        private readonly MongoRepository<StudentModel> _studentRepo;
        public HomeController(MongoDbContext context, AccountService service)
        {
            _studentRepo = new MongoRepository<StudentModel>(context, "Student");
            _service = service;
        }

        public async Task<IActionResult> Student()
        {
            var students = await _studentRepo.GetAllAsync();
            return View(students);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(StudentModel student)
        {
            if (!ModelState.IsValid)
                return View(student);

            await _studentRepo.CreateAsync(student);

            return RedirectToAction("Student");

        }

        public async Task<IActionResult> Edit(string id)
        {
            var ObjModel = await _studentRepo.GetByIdAsync(id);
            return View(ObjModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(StudentModel studentModel)
        {
            if (!ModelState.IsValid)
                return View(studentModel);

            await _studentRepo.UpdateAsync(studentModel.Id, studentModel);
            return RedirectToAction("Student");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var student = await _studentRepo.GetByIdAsync(id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(StudentModel studentModel)
        {
            await _studentRepo.DeleteAsync(studentModel.Id);
            
            return RedirectToAction("Student");
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _service.LoginAsync(email, password);
            if (user != null)
            {
                TempData["User"] = user.Name;
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Message = "Invalid credentials.";
            return View();
        }
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Signup(LoginModel model)
        {
            bool success = await _service.RegisterAsync(model);
            if (success)
                return RedirectToAction("Login");

            ViewBag.Message = "Email already exists.";
            return View();
        }
    }
}
