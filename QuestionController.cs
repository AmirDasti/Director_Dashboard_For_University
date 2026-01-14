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
    public class QuestionController : Controller
    {
        public PapersRepo paperrepo = new PapersRepo();
        public CoursesRepo courserepo = new CoursesRepo();
        public TopicsRepo topicrepo = new TopicsRepo();
        public CLORepo clorepo = new CLORepo();
        public QuestionRepo questionrepo = new QuestionRepo();
        public AssignCoursesRepo assigncourserepo = new AssignCoursesRepo();
        #region getpost
        // GET: Professor/Question
        public ActionResult Index()
        {
            var userID = Session["UserID"].ToString();
            var list = questionrepo.SelectQuestion(int.Parse(userID));
            return View(list);
        }

        // GET: Professor/Question/Details/5
        public ActionResult Details(int id)
        {
            var rc = questionrepo.GetByID(id);
            return View(rc);
        }

        // GET: Professor/Question/Create
        public ActionResult Create(int? id)
        {
            using (var db_Context = new db_model())
            {
                var userID = Session["UserID"].ToString();
                var Vm = new QuestionVm()
                {
                    Dropdown_Papers = DropdownPapers(int.Parse(userID)),
                    Paper_Name = db_Context.tbl_Papers.FirstOrDefault(x => x.Paper_ID == id).Paper_Term,
                    Paper_ID = db_Context.tbl_Papers.FirstOrDefault(x => x.Paper_ID == id).Paper_ID,
                    Dropdown_CLOS = DropdownCLO(),
                };

                return View(Vm);
            }
        }

        // POST: Professor/Question/Create
        [HttpPost]
        public ActionResult Create(QuestionVm Vm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // TODO: Add insert logic here
                    var userID = Session["UserID"].ToString();
                    Vm.User_ID = int.Parse(userID);

                    questionrepo.InsertQuestion(Vm);

                    return RedirectToAction("Index", "Paper", new { area = "Professor" });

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

        // GET: Professor/Question/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id.HasValue)
            {
                var userID = Session["UserID"].ToString();
                var vm = questionrepo.GetByID(id.Value);
                vm.Dropdown_AssignCourses = DropdownAssignCourse(int.Parse(userID));
                //vm.Dropdown_Courses = DropdownCourse();
                vm.Dropdown_Topics = DropdownTopic();
                vm.Dropdown_CLOS = DropdownCLO();
                return View(vm);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        // POST: Professor/Question/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, QuestionVm Vm)
        {
            try
            {
                // TODO: Add update logic here
                var userID = Session["UserID"].ToString();
                Vm.User_ID = int.Parse(userID);
                // TODO: Add update logic here
                questionrepo.EditQuestion(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Professor/Question/Delete/5
        public ActionResult Delete(int id)
        {
            questionrepo.DeleteQuestion(id);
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

        public List<SelectListItem> DropdownPapers(int userid)
        {
            var list = assigncourserepo.SelectPapers(userid).Select(x => new SelectListItem
            {
                Value = x.Paper_ID.ToString(),
                Text = x.Paper_Term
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

        #region method for cascading
        public ActionResult Dropdown_Topicsjson(int id)
        {
            var list = topicrepo.SelectTopic().Where(x => x.Course_ID == id).Select(x => new SelectListItem
            {
                Value = x.Topic_ID.ToString(),
                Text = x.Topic_Name
            });
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        #endregion method for cascading
    }
}
