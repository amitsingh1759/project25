using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace project24.Models
{
    public class register
    {
        [Required(ErrorMessage="Enter Name")]
        public string Name { get; set; }
         [Required(ErrorMessage = "Enter Email")]
        public string Email { get; set; }
         [Required(ErrorMessage = "Enter Password")]
        public string Password { get; set; }
         [Required(ErrorMessage = "Enter Mobile")]
         public string Mobile { get; set; }
        [Required(ErrorMessage="Enter Qualification")]
        public string Qualification { get; set; }
         [Required(ErrorMessage = "Enter Confirm Password")]
        public string Cpassword { get; set; }
         
        public string InsertRegister()
         {
             string msg = "";
             DBManager db = new DBManager();
             msg = (Name + "" + Email + "" + Password + "" + Cpassword + "" + Mobile + "" + Qualification + "" + DateTime.Now.ToString());
             if (Password == Cpassword)
             {
                 string cmd = "insert into tbl_registration values('" + Name + "','" + Email + "','" + Mobile + "','" + Password + "','" + Qualification + "','" + DateTime.Now.ToString() + "')";

                 String cmd2 = "insert into tbl_login values('" + Email + "','" + Password + "','1','user','1','"+DateTime.Now.ToString()+"')";
                 if (db.MyInsertUpdateDelete(cmd)&& db.MyInsertUpdateDelete(cmd2))
                     msg = "Registration Successfully";
                 else
                     msg = "server error";
             }
             else
             {
                 msg = "Password does not match";
             }
             return msg;
         }        
    }
}