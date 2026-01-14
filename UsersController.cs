using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UniProject2.Models;
using UniProject2.VIewModel;
using UniProject2.Repository;
using System.IO;

namespace UniProject2.Areas.Admin.Controllers
{
    public class UsersController : Controller
    {
        public UserRepo userrepo = new UserRepo();
        private string filname;
        #region get post
        // GET: Admin/Users
        public ActionResult Index()
        {
            var list = userrepo.SelectUsers();
            return View(list);
        }

        // GET: Admin/Users/Details/5
        public ActionResult Details(int id)
        {
            var rc = userrepo.GetByID(id);
            return View(rc);
        }

        // GET: Admin/Users/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Users/Create
        [HttpPost]
        public ActionResult Create(UserVm Vm, HttpPostedFileBase file)
        {
            try
            {
                if(file != null)
                {
                    string _FileName = Path.GetFileName(file.FileName);
                    string _path = Path.Combine(Server.MapPath("~/Areas/Admin/UserImages"), _FileName);
                    file.SaveAs(_path);
                    filname = "/Areas/Admin/UserImages/" + _FileName;
                }
                // TODO: Add insert logic here
                Vm.User_Image = filname;
                userrepo.InsertUser(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Admin/Users/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id.HasValue)
            {
                var Vm = userrepo.GetByID(id.Value);
                return View(Vm);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        // POST: Admin/Users/Edit/5
        [HttpPost]
        public ActionResult Edit(UserVm Vm, HttpPostedFileBase file)
        {
            try
            {
                if (file != null)
                {
                    if (file.ContentLength > 0)
                    {
                        string _FileName = Path.GetFileName(file.FileName);
                        string _path = Path.Combine(Server.MapPath("~/Areas/Admin/UserImages"), _FileName);
                        file.SaveAs(_path);
                        filname = "/Areas/Admin/UserImages" + _FileName;
                    }
                }
                // TODO: Add update logic here
                Vm.User_Image = filname;
                userrepo.EditUser(Vm);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Admin/Users/Delete/5
        public ActionResult Delete(int id)
        {
            userrepo.DeleteUser(id);
            return RedirectToAction("Index");
        }
#endregion get post
    }
}
