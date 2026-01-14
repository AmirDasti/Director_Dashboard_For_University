using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UniProject2.Models;
using UniProject2.VIewModel;
using UniProject2.Repository;


namespace UniProject2.Areas.Director.Controllers
{
    public class PapersController : Controller
    {
        public CoursesRepo courserepo = new CoursesRepo();
        public TopicsRepo topicsrepo = new TopicsRepo();
        public QuestionRepo questionrepo = new QuestionRepo();
        public CLORepo clorepo = new CLORepo();
        public PapersRepo paperrepo = new PapersRepo();
        public AssignCoursesRepo assigncourserepo = new AssignCoursesRepo();
        // GET: Director/Papers
        public ActionResult Index()
        {
            var list = paperrepo.SelectPaperss();
            return View(list);
        }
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
        #endregion
    }
}