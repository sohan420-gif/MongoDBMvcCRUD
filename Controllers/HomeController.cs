using Microsoft.AspNetCore.Mvc;
using MongoDbMvc.Models;
using MongoDbMvc.MongoDbService;
using System.Diagnostics;

namespace MongoDbMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly MongoRepository<StudentModel> _studentRepo;
        public HomeController(ILogger<HomeController> logger, MongoDbContext context)
        {
            _logger = logger;
            _studentRepo = new MongoRepository<StudentModel>(context, "Student");
        }

        public IActionResult Student()
        {
            var students = _studentRepo.GetAllAsync().Result;
            return View(students);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(StudentModel student)
        {
            if (ModelState.IsValid)
            {
                _studentRepo.CreateAsync(student).Wait();
                return RedirectToAction("Student");
            }
            return View("Create", student);
        }

        public IActionResult Edit(string id )
        {
            var ObjModel = _studentRepo.GetByIdAsync(id).Result;
            return View(ObjModel);
        }

        [HttpPost]
        public IActionResult Edit(StudentModel studentModel)
        {
            _studentRepo.UpdateAsync(studentModel.Id, studentModel).Wait();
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
    }
}
