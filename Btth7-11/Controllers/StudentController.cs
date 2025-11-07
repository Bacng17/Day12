using Btth7_11.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Btth7_11.Controllers
{
    [Route("Admin/Student")]
    public class StudentController : Controller
    {
        private List<Student> listStudents = new List<Student>();
        public StudentController()
        {
            listStudents = new List<Student>()
            {
                new Student() { Id = 101, Name = "Hải Nam", Branch = Branch.IT,
                Gender = Gender. Male, IsRegular=true,
                Address = "A1-2018", Email = "nam@g.com" },
                new Student() { Id = 102, Name = "Minh Tú", Branch = Branch. BE,
                Gender = Gender. Female, IsRegular=true,
                Address = "A1-2019", Email = "tu@g.com"},
                new Student() { Id = 103, Name = "Hoàng Phong", Branch = Branch.CE,
                Gender = Gender. Male, IsRegular=false,
                Address = "A1-2020", Email = "phong@g.com" },
                new Student() { Id = 104, Name = "Xuân Mai", Branch = Branch.EE,
                Gender = Gender. Female, IsRegular = false,
                Address = "A1-2021", Email = "mai@g.com" }
            };
        }
       
        [HttpGet("List")]
        public IActionResult Index()
        {
            return View(listStudents);
        }
       
        [HttpGet("Add")]
        public IActionResult Create()
        {
            
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();

            
            ViewBag.AllBranches = new List<SelectListItem>()
            {
                new SelectListItem { Text = "CNTT", Value = Branch.IT.ToString() },
                new SelectListItem { Text = "Kinh tế", Value = Branch.BE.ToString() },
                new SelectListItem { Text = "Công trình", Value = Branch.CE.ToString() },
                new SelectListItem { Text = "Điện - Điện tử", Value = Branch.EE.ToString() }
            };
            return View();
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Create(Student s)
        {
            if (ModelState.IsValid)
            {
                
                if (s.Avatar != null)
                {
                    string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + s.Avatar.FileName;
                    string filePath = Path.Combine(uploadFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await s.Avatar.CopyToAsync(fileStream);
                    }

                   
                    s.AvatarPath = "/images/" + uniqueFileName;
                }

                s.Id = listStudents.Last().Id + 1;
                listStudents.Add(s);

                return View("Index", listStudents);
            }


            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
            ViewBag.AllBranches = new List<SelectListItem>()
            {
                new SelectListItem { Text = "CNTT", Value = Branch.IT.ToString() },
                new SelectListItem { Text = "Kinh tế", Value = Branch.BE.ToString() },
                new SelectListItem { Text = "Công trình", Value = Branch.CE.ToString() },
                new SelectListItem { Text = "Điện - Điện tử", Value = Branch.EE.ToString() }
            };
            return View(s);
        }


    }
}
