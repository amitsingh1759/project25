using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace project24.Models
{
    public class AddContact
    {
        public string InsertContact()
        {
            string msg = "";
            Contact c = new Contact();
            DBManager db = new DBManager();
            string cmd = "insert into tbl_contact values('" + c.Name + "','" + c.Email + "','" + c.Mobile + "','" + c.Message + "','" + DateTime.Now.ToString() + "')";
            if (db.MyInsertUpdateDelete(cmd))
                msg = "contact Inserted";
            else
                msg = "server error";
            return msg;
        }
    }
}