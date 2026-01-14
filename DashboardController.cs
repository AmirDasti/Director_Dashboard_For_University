using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UniProject2.Models;

namespace UniProject2.Areas.Professor.Controllers
{
    public class DashboardController : Controller
    {
        // GET: Professor/Dashboard
        public ActionResult Index()
        {
            using (var db_Context = new db_model())
            {
                var userID = Session["UserID"].ToString();
                //var list = assignrepo.SelectCourseAssign(int.Parse(userID));
                ViewBag.AssignCourses = db_Context.tbl_AssignCourse.Where(m => m.UserID.ToString() == userID).Count();
                ViewBag.CoveredTopics = db_Context.tbl_TopicsCovered.Where(m => m.User_ID.ToString() == userID).Count();
                ViewBag.Questions = db_Context.tbl_Questions.Where(m => m.User_ID.ToString() == userID).Count();
                ViewBag.Papers = db_Context.tbl_Papers.Where(m => m.User_ID.ToString() == userID).Count();
            }

            return View();
        }
        public ActionResult Logout()
        {
            Session.Abandon();
            return RedirectToAction("Login", "Home", new { area = "" });
        }
    }
}
