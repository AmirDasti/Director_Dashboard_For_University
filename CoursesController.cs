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
    public class CoursesController : Controller
    {
        public CLORepo clorepo = new CLORepo();
        public CoursesRepo courserepo = new CoursesRepo();
        #region getpost
        // GET: HOD/Courses
        public ActionResult Index()
        {
            var userID = Session["UserID"].ToString();
            var list = courserepo.SelectCourse(int.Parse(userID));
            return View(list);
        }

        // GET: HOD/Courses/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: HOD/Courses/Create
        public ActionResult Create()
        {
            var Vm = new PaperVm()
            {
                Dropdown_CLOs = DropdownCLO(),
            };
            return View(Vm);
        }

        // POST: HOD/Courses/Create
        [HttpPost]
        public ActionResult Create(CoursesVm Vm)
        {
            try
            {
                // TODO: Add insert logic here
                var userID = Session["UserID"].ToString();
                Vm.User_ID = int.Parse(userID);
                courserepo.InsertCourse(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: HOD/Courses/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id.HasValue)
            {
                var Vm = courserepo.GetByID(id.Value);
                Vm.Dropdown_CLO = DropdownCLO();
                return View(Vm);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        // POST: HOD/Courses/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, CoursesVm Vm)
        {
            try
            {
                // TODO: Add update logic here
                var userID = Session["UserID"].ToString();
                Vm.User_ID = int.Parse(userID);
                // TODO: Add update logic here
                courserepo.EditCourse(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: HOD/Courses/Delete/5
        public ActionResult Delete(int id)
        {
            courserepo.DeleteCourse(id);
            return RedirectToAction("Index");
        }


        #endregion getpost
        #region dropdown
        public List<SelectListItem> DropdownCLO()
        {
            var list = clorepo.SelectClOs().Select(x => new SelectListItem
            {
                Value = x.CLO_ID.ToString(),
                Text = x.CLO_Name
            });
            return list.ToList();
        }
        #endregion dropdown
    }

}
