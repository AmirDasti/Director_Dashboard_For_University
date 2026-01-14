using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace UniProject2.Areas.Professor.Controllers
{
    public class TaskController : Controller
    {
        // GET: Professor/Task
        public ActionResult Index()
        {
            return View();
        }

        // GET: Professor/Task/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Professor/Task/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Professor/Task/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Professor/Task/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Professor/Task/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Professor/Task/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Professor/Task/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
