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
    public class PaperController : Controller
    {
        public CoursesRepo courserepo = new CoursesRepo();
        public TopicsRepo topicsrepo = new TopicsRepo();
        public QuestionRepo questionrepo = new QuestionRepo();
        public CLORepo clorepo = new CLORepo();
        public PapersRepo paperrepo = new PapersRepo();
        public AssignCoursesRepo assigncourserepo = new AssignCoursesRepo();
        #region getpost
        // GET: Professor/Paper
        public ActionResult Index()
        {
            //var userID = Session["UserID"].ToString();
            var list = paperrepo.SelectPaperss();
            return View(list);

            //var userID = Session["UserID"].ToString();
            //var list = paperrepo.SelectPapers(int.Parse(userID));
            //return View(list);
        }

        public JsonResult GetQuestions(int paperID)
        {
            //var userID = Session["UserID"].ToString();
            var list = questionrepo.SelectQuestionofPaper(paperID);

            return Json(list, JsonRequestBehavior.AllowGet);
        }

        // GET: Professor/Paper/Details/5
        public ActionResult Details(int id)
        {
            var rc = paperrepo.GetByID(id);

            return View(rc);
        }

        // GET: Professor/Paper/Create
        public ActionResult Create()
        {
            var userID = Session["UserID"].ToString();
            var Vm = new PaperVm()
            {
                //Dropdown_Courses = DropdownCourse(),
                Dropdown_AssignCourses = DropdownAssignCourse(int.Parse(userID)),
                Dropdown_Topics = DropdownTopic(),
                Dropdown_CLOs = DropdownCLO(),
                Dropdown_Questions = DropdownQuestion()
            };
            return View(Vm);
        }

        // POST: Professor/Paper/Create
        [HttpPost]
        public ActionResult Create(PaperVm Vm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // TODO: Add insert logic here
                    var userID = Session["UserID"].ToString();
                    Vm.User_ID = int.Parse(userID);
                    paperrepo.InsertPapers(Vm);
                    return RedirectToAction("Index");
                }
                catch (Exception exp)
                {
                    return View(exp.Message);
                }
            }
            else
            {
                var errors = ModelState.Select(x => x.Value.Errors)
                           .Where(y => y.Count > 0)
                           .ToList();

                return View(errors);
            }
        }

        // GET: Professor/Paper/Edit/5
        public ActionResult Edit(int? id)
        {

            if (id.HasValue)
            {
                var userID = Session["UserID"].ToString();
                var vm = paperrepo.GetByID(id.Value);
                //vm.Dropdown_Courses = DropdownCourse();
                vm.Dropdown_AssignCourses = DropdownAssignCourse(int.Parse(userID));
                vm.Dropdown_Topics = DropdownTopic();
                vm.Dropdown_CLOs = DropdownCLO();
                vm.Dropdown_Questions = DropdownQuestion();
                return View(vm);
            }
            else
            {
                return RedirectToAction("Index");
            }

        }

        // POST: Professor/Paper/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, PaperVm Vm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // TODO: Add update logic here
                    var userID = Session["UserID"].ToString();
                    Vm.User_ID = int.Parse(userID);
                    // TODO: Add update logic here
                    paperrepo.EditPapers(Vm);
                    return RedirectToAction("Index");
                }
                catch (Exception exp)
                {
                    return View(exp.Message);
                }
            }
            else
            {
                var errors = ModelState.Select(x => x.Value.Errors)
                           .Where(y => y.Count > 0)
                           .ToList();

                return View(errors);
            }
        }

        // GET: Professor/Paper/Delete/5
        public ActionResult Delete(int id)
        {
            paperrepo.DeletePaper(id);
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
        public List<SelectListItem> DropdownAssignCourse(int userid)
        {
            var list = assigncourserepo.SelectCourseAssign(userid).Select(x => new SelectListItem
            {
                Value = x.Course_ID.ToString(),
                Text = x.AssignCourse_Name
            });
            return list.ToList();
        }
        public List<SelectListItem> DropdownTopic()
        {
            var list = topicsrepo.SelectTopic().Select(x => new SelectListItem
            {
                Value = x.Topic_ID.ToString(),
                Text = x.Topic_Name
            });
            return list.ToList();
        }
        public List<SelectListItem> DropdownCLO()
        {
            var list = clorepo.SelectClOs().Select(x => new SelectListItem
            {
                Value = x.CLO_ID.ToString(),
                Text = x.CLO_Name
            }).OrderBy(y => y.Text);

            return list.ToList();
        }
        public List<SelectListItem> DropdownQuestion()
        {
            var list = questionrepo.SelectQuestions().Select(x => new SelectListItem
            {
                Value = x.Question_ID.ToString(),
                Text = x.Question_Text
            });
            return list.ToList();
        }
        #endregion dropdown

        public ActionResult FillTopic(int courseid)
        {
            var cities = topicsrepo.GetTopicsByCourseID(courseid);
            return Json(cities, JsonRequestBehavior.AllowGet);
        }
    }
}
