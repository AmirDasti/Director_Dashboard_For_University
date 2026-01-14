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
    public class TopicsController : Controller
    {
        public CoursesRepo courserepo = new CoursesRepo();
        public TopicsRepo topicrepo = new TopicsRepo();
        #region getpost
        // GET: HOD/Topics
        public ActionResult Index()
        {
            var userID = Session["UserID"].ToString();
            var list = topicrepo.SelectTopics(int.Parse(userID));
            return View(list);
        }

        // GET: HOD/Topics/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: HOD/Topics/Create
        public ActionResult Create()
        {
            var Vm = new TopicsVm()
            {
                Dropdown_Courses = DropdownCourse(),
            };
            return View(Vm);
        }

        // POST: HOD/Topics/Create
        [HttpPost]
        public ActionResult Create(TopicsVm Vm)
        {
            try
            {
                // TODO: Add insert logic here
                var userID = Session["UserID"].ToString();
                Vm.User_ID = int.Parse(userID);
                topicrepo.InsertTopic(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: HOD/Topics/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id.HasValue)
            {
                var vm = topicrepo.GetByID(id.Value);
                vm.Dropdown_Courses = DropdownCourse();
                return View(vm);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        // POST: HOD/Topics/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, TopicsVm Vm)
        {
            try
            {
                // TODO: Add update logic here
                var userID = Session["UserID"].ToString();
                Vm.User_ID = int.Parse(userID);
                // TODO: Add update logic here
                topicrepo.EditTopic(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: HOD/Topics/Delete/5
        public ActionResult Delete(int id)
        {
            topicrepo.DeleteTopic(id);
            return RedirectToAction("Index");
        }

        #endregion getpost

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
        #endregion dropdown

       
    }
}
