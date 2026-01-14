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
    public class CoveredTopicsByProfessorController : Controller
    {
        public CoveredTopicsRepo covertopicrepo = new CoveredTopicsRepo();
        // GET: Director/CoveredTopicsByProfessor
        public ActionResult Index()
        {
            var list = covertopicrepo.SelectCoverTopic();
            return View(list);
        }
        public ActionResult NotSelected()
        {
            var list = covertopicrepo.SelectCoverTopic();
            return View(list);
        }
    }
}