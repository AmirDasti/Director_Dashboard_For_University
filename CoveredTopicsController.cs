using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UniProject2.Models;
using UniProject2.VIewModel;
using UniProject2.Repository;

namespace UniProject2.Areas.Professor.Controllers
{
    public class CoveredTopicsController : Controller
    {   
        public CoursesRepo courserepo = new CoursesRepo();
        public TopicsRepo topicrepo = new TopicsRepo();
        public CoveredTopicsRepo covertopicrepo = new CoveredTopicsRepo();
        public AssignCoursesRepo assigncourserepo = new AssignCoursesRepo();

        #region getpost
        // GET: Professor/CoveredTopics
        public ActionResult Index()
        {
            var userID = Session["UserID"].ToString();
            var list = covertopicrepo.SelectCoverTopics(int.Parse(userID));
            return View(list);
        }

        // GET: Professor/CoveredTopics/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Professor/CoveredTopics/Create
        public ActionResult Create()
        {
            var userID = Session["UserID"].ToString();
            var Vm = new TopicsCoverdVm()
            {
                Dropdown_AssignCourses = DropdownAssignCourse(int.Parse(userID)),
                Dropdown_Topics = DropdownTopic()
            };
            return View(Vm);
        }

        // POST: Professor/CoveredTopics/Create
        [HttpPost]
        public ActionResult Create(TopicsCoverdVm Vm)
        {
            try
            {
                // TODO: Add insert logic here
                var userID = Session["UserID"].ToString();
                Vm.User_ID = int.Parse(userID);
                covertopicrepo.InsertCoverTopic(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Professor/CoveredTopics/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id.HasValue)
            {
                var userID = Session["UserID"].ToString();
                var vm = covertopicrepo.GetByID(id.Value);
                vm.Dropdown_AssignCourses = DropdownAssignCourse(int.Parse(userID));
                vm.Dropdown_Topics = DropdownTopic();
                return View(vm);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        // POST: Professor/CoveredTopics/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, TopicsCoverdVm Vm)
        {
            try
            {
                // TODO: Add update logic here
                var userID = Session["UserID"].ToString();
                Vm.User_ID = int.Parse(userID);
                // TODO: Add update logic here
                covertopicrepo.EditCoverTopic(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Professor/CoveredTopics/Delete/5
        public ActionResult Delete(int id)
        {
            covertopicrepo.DeleteCoverTopic(id);
            return RedirectToAction("Index");
        }

        #endregion getpost

        #region dropdown
        public List<SelectListItem> DropdownAssignCourse(int userid)
        {
            var list = assigncourserepo.SelectCourseAssign(userid).Select(x => new SelectListItem
            {
                Value = x.AssignCourseID.ToString(),
                Text = x.AssignCourse_Name
            });
            return list.ToList();
        }
        public List<SelectListItem> DropdownCourse()
        {
            var list = courserepo.SelectCourses().Select(x => new SelectListItem
            {
                Value = x.Course_ID.ToString(),
                Text = x.Course_Name
            });
            return list.ToList();
        }
        public List<SelectListItem> DropdownTopic()
        {
            var list = topicrepo.SelectTopic().Select(x => new SelectListItem
            {
                Value = x.Topic_ID.ToString(),
                Text = x.Topic_Name
            });
            return list.ToList();
        }

        #endregion dropdown
    }
}
