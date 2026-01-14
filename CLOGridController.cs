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
    public class CLOGridController : Controller
    {
        public CLOGridRepo clogridrepo = new CLOGridRepo();
        // GET: Professor/CLOGrid
        public ActionResult Index()
        {
            var list = clogridrepo.SelectCLOGrid();
            return View(list);
        }

        // GET: Professor/CLOGrid/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Professor/CLOGrid/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Professor/CLOGrid/Create
        [HttpPost]
        public ActionResult Create(CLOGridVm Vm)
        {
            try
            {
                // TODO: Add insert logic here
                clogridrepo.InsertCLOGrid(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Professor/CLOGrid/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id.HasValue)
            {
                var Vm = clogridrepo.GetByID(id.Value);
                return View(Vm);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        // POST: Professor/CLOGrid/Edit/5
        [HttpPost]
        public ActionResult Edit(CLOGridVm Vm)
        {
            try
            {
                // TODO: Add update logic here
                clogridrepo.EditCLOGrid(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Professor/CLOGrid/Delete/5
        public ActionResult Delete(int id)
        {
            clogridrepo.DeleteCLOGrid(id);
            return RedirectToAction("Index");
        }
    }
}
