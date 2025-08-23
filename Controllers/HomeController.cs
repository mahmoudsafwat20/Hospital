
using Hospital.DataAccess;
using Hospital.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;



        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public ViewResult Doctors(string? Name , string? Specialization , int Page = 1)
        {

            var doctors = _context.Doctors.AsQueryable();

            if (Name is not null)
            {
                doctors = doctors.Where(e=>e.Name.Contains(Name));

            }
            if (Specialization is not null)
            {
                doctors = doctors.Where(e => e.Specialization.Contains(Specialization));

            }
            ViewBag.Specializations = _context.Doctors
            .Select(d => d.Specialization)
            .Distinct()
            .ToList();

            ViewBag.TotalNumOfPages = Math.Ceiling(doctors.Count()/3.0);

            ViewBag.CurrentPage = Page;
            doctors = doctors.Skip((Page - 1) * 3).Take(3);

            return View(doctors.ToList());
        }
        [HttpGet]

        public ViewResult ReservationsManagement()
        {
            var reservations = _context.BookDoctors
            .Include(r => r.Doctor)
            .ToList();

            return View(reservations.ToList());
        
        }
        [HttpGet]
        public IActionResult CompleteAppointment(int? doctorId)
        {
            ViewBag.DoctorId = doctorId;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteAppointment(int doctorId, string Name, DateTime AppointmentDate, TimeSpan AppointmentTime)
        {
            var doctor = _context.Doctors.Find(doctorId);
            if (doctor is null)
            {
                return View("Error"); 
            }

            var bookDoctor = new BookDoctor
            {
                DoctorId = doctorId,
                PatientName = Name,
                AppointmentDate = AppointmentDate,
                AppointmentTime = AppointmentTime
            };

            await _context.BookDoctors.AddAsync(bookDoctor);
            _context.SaveChanges();

            return RedirectToAction("ReservationsManagement");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
