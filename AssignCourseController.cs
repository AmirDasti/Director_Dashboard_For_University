using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UniProject2.Models;
using UniProject2.VIewModel;
using UniProject2.Repository;

namespace UniProject2.Areas.HOD.Controllers
{
    public class AssignCourseController : Controller
    {
        public CoursesRepo courserepo = new CoursesRepo();
        public UserRepo userrepo = new UserRepo();
        public AssignCoursesRepo assigncourserepo = new AssignCoursesRepo();

        #region get post
        // GET: HOD/AssignCourse
        public ActionResult Index()
        {
            var list = assigncourserepo.Select();
            return View(list);
        }

        // GET: HOD/AssignCourse/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: HOD/AssignCourse/Create
        public ActionResult Create()
        {
            var Vm = new AssignCoursesVm()
            {
                Dropdown_Courses = DropdownCourse(),
                Dropdown_Professors = DropdownProfessor()
                
            };
            return View(Vm);
        }

        // POST: HOD/AssignCourse/Create
        [HttpPost]
        public ActionResult Create(AssignCoursesVm Vm)
        {
            try
            {
                // TODO: Add insert logic here
                assigncourserepo.Insert(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: HOD/AssignCourse/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id.HasValue)
            {
                var vm = assigncourserepo.GetByID(id.Value);
                vm.Dropdown_Courses = DropdownCourse();
                vm.Dropdown_Professors = DropdownProfessor();
                return View(vm);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        // POST: HOD/AssignCourse/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, AssignCoursesVm Vm)
        {
            try
            { 
                // TODO: Add update logic here
                assigncourserepo.Edit(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: HOD/AssignCourse/Delete/5
        public ActionResult Delete(int id)
        {
            assigncourserepo.Delete(id);
            return RedirectToAction("Index");
        }

        #endregion get post

        #region dropdown
        public List<SelectListItem> DropdownCourse()
        {
            var list = courserepo.SelectCourses().Select(x => new SelectListItem
            {
                Value = x.Course_ID.ToString(),
                Text = x.Course_Name
            });
            return list.ToList();
        }
        public List<SelectListItem> DropdownProfessor()
        {
            var list = userrepo.SelectUsers().Where(x=>x.UserType_ID==4).Select(x => new SelectListItem
            {
                Value = x.User_ID.ToString(),
                Text = x.User_FullName
            });
            return list.ToList();
        }
        #endregion dropdown

    }
}
