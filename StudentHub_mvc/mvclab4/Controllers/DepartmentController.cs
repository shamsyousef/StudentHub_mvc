using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using mvclab4.Models;

namespace mvclab4.Controllers
{
    public class DepartmentController : Controller
    {
        MyContext db = new MyContext();
        public IActionResult GetAll()
        {
            var depts = db.Departments.ToList();
            return View(depts);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(Department dept)
        {
            
                db.Departments.Add(dept);
                db.SaveChanges();
                return RedirectToAction("GetAll");
            
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var dept = db.Departments.Find(id);
            if (dept == null)
            {
                return RedirectToAction("GetAll");
            }
            return View(dept);
        }

        [HttpPost]
        public IActionResult Edit(Department dept)
        {
            
                db.Update(dept);
                db.SaveChanges();
                return RedirectToAction("GetAll");
            
        }
        public IActionResult Delete(int id)
        {
            var dept = db.Departments.Find(id);
            if (dept != null)
            {
                db.Departments.Remove(dept);
                db.SaveChanges();
            }
            return RedirectToAction("GetAll");
        }
        public IActionResult Index()
        {
            return View();
        }

    }
}
