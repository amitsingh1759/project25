using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;


    public class DBManager
    {
        SqlConnection con = new SqlConnection("Data Source=HP;Initial Catalog=App24;Integrated Security=true");
        SqlCommand cmd = null;
        DataTable dt = new DataTable();
        public bool MyInsertUpdateDelete(string command)
        {
            cmd = new SqlCommand(command, con);
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            int n = cmd.ExecuteNonQuery();
            if (n > 0)
                return true;
            else
                return false;
        }
        public DataTable DisplayAllRecords(string command)
        {
            cmd = new SqlCommand(command, con);
            dt = new DataTable();
            SqlDataAdapter sa = new SqlDataAdapter(command, con);
            sa.Fill(dt);
            return dt;
        }
        
        public int getcount(string command)
        {
            if(con.State==ConnectionState.Closed)
            {
                con.Open();
            }
            cmd = new SqlCommand(command, con);
            int n = (int)cmd.ExecuteScalar();
            if (n > 0)
                return n;
            else
                return 0;
        }
    }
