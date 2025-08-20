using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace project24.Models
{
    public class complain
    {
        [Required(ErrorMessage = "Enter Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Enter Email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Enter Mobile")]
        public string Mobile { get; set; }
        [Required(ErrorMessage = "Enter Complain Here")]
        public string Message { get; set; }

        public string InsertComplain()
        {
            string msg = "";
            complain c = new complain();
            DBManager db = new DBManager();
            string cmd = "insert into tbl_complain values('" + Name + "','" + Email + "','" + Mobile + "','" + Message + "','" + DateTime.Now.ToString() + "')";
            if (db.MyInsertUpdateDelete(cmd))
                msg = "complain Inserted";
            else
                msg = "server error";
            return msg;
        }
        public string Del_complain(string del)
        {
            string msg = "";
            string cmd = "delete from tbl_complain where id='" + del + "'";
            DBManager db = new DBManager();
            if (db.MyInsertUpdateDelete(cmd))
                msg = "Record Deleted";
            else
                msg = "error";
            return msg;
        }
    }
}