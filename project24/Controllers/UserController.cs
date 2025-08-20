using project24.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Data;
using System.Data.SqlClient;

namespace project24.Controllers
{
    public class UserController : Controller
    {
        //
        // GET: /User/
        DBManager db = new DBManager();
        public ActionResult Index()
        {
            return View();
        }
        
        public ActionResult Complain()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Complain(complain c)
        {

            ViewBag.msg = c.InsertComplain();
            return View();
        }
        public ActionResult ChangePassword()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Myprofile(string id)
        {
            string cmd = "select * from tbl_registration where email='" + id + "'";
            DataTable dt = db.DisplayAllRecords(cmd);
            Session["uid"] = id;
            if (dt.Rows.Count > 0)
            {
                
                ViewBag.name = dt.Rows[0]["name"];
                ViewBag.email = dt.Rows[0]["email"];
                ViewBag.mobile = dt.Rows[0]["mobile"];
                ViewBag.qualification = dt.Rows[0]["qualification"];
            }
            return View();
        }
        public ActionResult Feedback()
        {
            return View();
        }
        public ActionResult Logout()
        {
            return View();
        }
    }
}
