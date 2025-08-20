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
    public class HomeController : Controller
    {
        //
        // GET: /Home/
        DBManager db = new DBManager();
        public ActionResult Index()
        {
            string name = "456435646"; 
            Encription_decription c = new Encription_decription();
            string enc = c.Encription(name);
            Response.Write("Enc is:" + enc);
            Response.Write("Dec is:" + c.Decription(enc));
            return View();
        }

         public ActionResult Events()
        {
            string cmd = "select count(comment) from tbl_comment_like";
            int n = db.getcount(cmd);
            ViewBag.msg = n;
            return View();
        }
//code for about page
        public ActionResult AboutUs()
        {
            return View();
        }
//code for gallery
        public ActionResult Gallery()
        {
            return View();
        }
        // code for register
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(register r)
        {
            ViewBag.msg = r.InsertRegister();
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(Login lg)
        {
            string type="";
            string cmd = "select * from tbl_login where userid='" + lg.userid + "' and password='" + lg.password + "' and status=1";
            DBManager db = new DBManager();
            DataTable dt = db.DisplayAllRecords(cmd);
            if(dt.Rows.Count>0)
            {
                type = dt.Rows[0]["type"].ToString();
                if(type=="user")
                {
                    Session["uid"] = lg.userid;
                    Response.Redirect("/User/Index");
                }
               

                else if (type == "admin")
                {
                    Session["aid"] = lg.userid;
                    Response.Redirect("/Admin/Index");
                }
                else
                {
                    ViewBag.Msg = "Invalid Type";
                }
            }
            return View();
        }

        //code for contactus
        public ActionResult ContactUs()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ContactUs(Contact c) 
            {
                //Contact me = new Contact();
                ViewBag.msg = c.InsertContact();
                return View();
            }
        [HttpGet]
        public ActionResult Del_contact(string del)
        {
            Contact c = new Contact();
            ViewBag.msg = c.Del_contact(del);

            return View();
        }
        [HttpGet]
        public ActionResult Update_contact(string up)
        {
            string cmd = "select * from tbl_contact where cid='" + up + "'";
            DataTable dt = db.DisplayAllRecords(cmd);
            if(dt.Rows.Count>0)
            {
                ViewBag.id = dt.Rows[0]["cid"]; 
                ViewBag.name = dt.Rows[0]["name"];
            }
            return View();
        }
        [HttpPost]
        public ActionResult Update_contact(string txtname,string txtid)
        {
            Contact c = new Contact();
            ViewBag.msg = c.Update_contact(txtname,txtid);
            return View();
        }
        

        //code for comment

    public JsonResult AddComment(string Id,string Com,string Lk)
        {
            var data = "";
            string query = "insert into tbl_comment_like(cLike,comment,eid,cdate) values('" + Lk + "','" + Com + "','" + Id + "','" + DateTime.Now.ToString() + "')";
            if (db.MyInsertUpdateDelete(query))
                data = "comment added";
            else
                data = "error";
            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}
