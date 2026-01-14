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
    public class AssignCoursesController : Controller
    {
        public AssignCoursesRepo assignrepo = new AssignCoursesRepo();
        // GET: Professor/AssignCourses
        public ActionResult Index()
        {
            var userID = Session["UserID"].ToString();
            var list = assignrepo.SelectCourseAssign(int.Parse(userID));
            return View(list);

        }
    }
}