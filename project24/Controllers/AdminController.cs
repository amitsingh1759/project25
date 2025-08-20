using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using project24.Models;

namespace project24.Controllers
{
    public class AdminController : Controller
    {
        //
        // GET: /Admin/

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult AddEvent()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddEvent(string txtdescription, string txtname, HttpPostedFileBase fupic)
        {
            string pic = Path.Combine(Server.MapPath("~/Content/Events"), fupic.FileName);
            fupic.SaveAs(pic);
            DBManager db = new DBManager();
            string cmd = "insert into tbl_Events values('" + txtname + "','" + txtdescription + "','" + fupic.FileName + "','" + DateTime.Now.ToString() + "')";
            if (db.MyInsertUpdateDelete(cmd) == true)
                Response.Write("<script>alert('Events Inserted')</script>");
            else
                Response.Write("<script>alert('Unable to Add')</script>");
            return View();
        }
        //View Events Data Using Ajax
        public JsonResult GetEvents()
        {
            string data = "", tbl = "";
            string cmd = "select * from tbl_Events";
            DBManager db = new DBManager();
            DataTable dt = db.DisplayAllRecords(cmd);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    tbl += "<tr><td>" + dt.Rows[i]["eid"] + "</td><td>" + dt.Rows[i]["name"] + "</td><td>" + dt.Rows[i]["discription"] + "</td><td><img src='../Content/Events/" + dt.Rows[i]["picture"] + "'style='height:80px'></td><td><span class='fa fa-trash-o'></span></td><td><span class='fa fa-edit'></span></td></tr>";
                }
                // tbl += "</table>";
            }
            data = tbl;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewLogin()
        {
            return View();
        }
        public JsonResult AllowBlock(string Id)
        {
            string data = "";
            string cmd = "update tbl_login set status=0 where lid='" + Id + "'";
            DBManager db = new DBManager();
            if (db.MyInsertUpdateDelete(cmd))
                data = "Admin Allowed";
            else
                data = "server error";
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AChangePassword()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AChangePassword(FormCollection fc)
        {
            if(fc[2]==fc[1])
            {
            string cmd = "update tbl_login set password='" + fc[1] + "' where password='" + fc[0] + "'";
            DBManager db = new DBManager();
            if (db.MyInsertUpdateDelete(cmd))
            
                ViewBag.msg="Password updated";
            else
                ViewBag.msg="Error";
           }
        else
        {
            ViewBag.msg="password and confirm password not match";
        }
        return View();
       }
        public ActionResult ViewComplain()
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult ViewComplain(string name)
        {
            string tbl = "";
            string cmd = "select * from tbl_complain inner join tbl_response on tbl_complain.id=tbl_response.cid";
            DBManager db = new DBManager();
            DataTable dt = db.DisplayAllRecords(cmd);
            if(dt.Rows.Count>0)
            {
                tbl += "<table class='table table-responsive'><tr><th>CID</th><th>Complain</th><th>Response</th><th>RDate</th><th>CDate</th></tr>";
                for(int i=0;i<dt.Rows.Count;i++)
                {
                    tbl += "<tr><td>" + dt.Rows[i]["cid"] + "</td><td>" + dt.Rows[i]["id"] + "</td><td>" + dt.Rows[i]["message"] + "</td><td>" + dt.Rows[i]["message"] + "</td><td>" + dt.Rows[i]["rdate"] + "</td><td>" + dt.Rows[i]["cdate"] + "</td></tr>";
                }
                tbl += "</table>";
                ViewBag.show = tbl;
            }
            return View();
        }
        [HttpGet]
        public ActionResult Del_complain(string del)
        {
            complain d = new complain();
            ViewBag.msg = d.Del_complain(del);
            return View();
        }
        public ActionResult MyResponse(string res)
        {
            ViewBag.id=res;
            return View();
        }
        [HttpPost]
        public ActionResult MyResponse(string txtid,string txtmessage)
        {
            string cmd = "insert into tbl_response values('" + txtid + "','" + txtmessage + "',getDate())";
            DBManager db = new DBManager();
            if (db.MyInsertUpdateDelete(cmd))
                ViewBag.msg = "Response Submitted";
            else
                ViewBag.msg = "error";
            return View();
        }
        public ActionResult ViewRegistration()
        {
            return View();
        } 
        public ActionResult ViewContact()
        {
            return View();
        }
    }
}
