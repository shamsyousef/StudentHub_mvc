using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mvclab4.Models;

namespace mvclab4.Controllers
{
    public class StudentController : Controller
    {
        MyContext db = new MyContext();
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var std = db.Students.Include(e => e.Department).ToList();
            return View(std);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.depts = new SelectList(db.Departments, "DeptId", "DeptName");
            return View();
         
        }
        [HttpPost]
        public IActionResult Create(Student std)

        {
            ModelState.Remove("Department");
            var existEmail = db.Students.FirstOrDefault(e => e.Email == std.Email);
            if (existEmail != null)
            {
                ViewBag.depts = new SelectList(db.Departments, "DeptId", "Name");
                ModelState.AddModelError("", "Email already Exist");
                return View();
            }
            if (std!=null && ModelState.IsValid)
            {
                db.Students.Add(std);
                db.SaveChanges();
                return RedirectToAction("GetAll");
            }
            ModelState.AddModelError("", "All Fields Required");
            ViewBag.depts = new SelectList(db.Departments, "DeptId", "DeptName");
            return View ();
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var std = db.Students
             .Include(s => s.Department)
             .FirstOrDefault(s => s.stdId == id);
            return View(std);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var std = db.Students.Find(id);
            if (std == null)
            {
                return RedirectToAction("GetAll");
            }

            ViewBag.depts = new SelectList(db.Departments, "DeptId", "DeptName");
            return View(std);
        }
        [HttpPost]
        public IActionResult Edit(Student std)
        {
            db.Update(std);
            db.SaveChanges();
            return RedirectToAction("GetAll");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var std = db.Students.Include(s => s.Department).FirstOrDefault(s => s.stdId == id);

            return View(std);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var std = db.Students.Find(id);
            db.Students.Remove(std);
            db.SaveChanges();
            return RedirectToAction("GetAll");
        }

    }
}

