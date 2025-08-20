using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace project24.Models
{
    public class Contact
    {
        
        [Required(ErrorMessage="Enter Name")]
        public string Name { get; set; }
         [Required(ErrorMessage = "Enter Email")]
        public string Email { get; set; }
         [Required(ErrorMessage = "Enter Mobile")]
        public string Mobile { get; set; }
         [Required(ErrorMessage = "Enter Message")]
        public string Message { get; set; }

         public string InsertContact()
         {
             string msg = "";
             //Contact c = new Contact();
             DBManager db = new DBManager();
             string cmd = "insert into tbl_contact values('"+Name+"','"+Email+"','"+Mobile+"','"+Message+"','"+DateTime.Now.ToString()+"')";
             if(db.MyInsertUpdateDelete(cmd))
                 msg = "contact Inserted";
             else
                 msg = "server error";
             return msg;
         }
        //code for display all data
        public string Del_contact(string del)
         {
             string msg = "";
             string cmd = "delete from tbl_contact where cid='" + del + "'";
             DBManager db = new DBManager();
             if (db.MyInsertUpdateDelete(cmd))
                 msg = "Record Deleted";
             else
                 msg = "error";
             return msg;
         }
        //code for update data

        public string Update_contact(string id,string name)
        {
            string cmd = "update tbl_contact set cid='" + id + "' where name='" + name + "'";
            DBManager db = new DBManager();
            if (db.MyInsertUpdateDelete(cmd))
                return "Record Update";
            else
                return "Error";
        }
    }
}