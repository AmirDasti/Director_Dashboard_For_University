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
    public class CLOController : Controller
    {
        CLORepo clorepo = new CLORepo();
        // GET: HOD/CLO
        public ActionResult Index()
        {
            var list = clorepo.SelectClOs();
            return View(list);
        }

        // GET: HOD/CLO/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: HOD/CLO/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: HOD/CLO/Create
        [HttpPost]
        public ActionResult Create(CLOVm Vm)
        {
            try
            {
                // TODO: Add insert logic here
                clorepo.InsertCLO(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: HOD/CLO/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id.HasValue)
            {
                var Vm = clorepo.GetByID(id.Value);
                return View(Vm);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        // POST: HOD/CLO/Edit/5
        [HttpPost]
        public ActionResult Edit(CLOVm Vm)
        {
            try
            {
                // TODO: Add update logic here
                clorepo.EditClO(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: HOD/CLO/Delete/5
        public ActionResult Delete(int id)
        {
            clorepo.DeleteClO(id);
            return RedirectToAction("Index");
        }

    }
}
