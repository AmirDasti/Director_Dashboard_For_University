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
    public class CommentsController : Controller
    {
        public CommentsRepo commentrepo = new CommentsRepo();
        // GET: Professor/Comments
        public ActionResult Index()
        {
            var list = commentrepo.SelectComments();
            return View(list);
        }
    }
}