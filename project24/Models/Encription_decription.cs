using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;

namespace project24.Models
{
    public class Encription_decription
    {
        public string Encription(string text)
        {
            byte[] b = ASCIIEncoding.ASCII.GetBytes(text);
            string enc = Convert.ToBase64String(b);
                return enc;
        }
        public string Decription(string text)
        {
            byte[] b = Convert.FromBase64String(text);
            string dnc = ASCIIEncoding.ASCII.GetString(b);
            return dnc;
        }
    }
}