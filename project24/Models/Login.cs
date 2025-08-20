using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace project24.Models
{
    public class Login
    {
        [Required(ErrorMessage = "Please Enter Userid")]      
        public string userid { get; set; }
        [Required(ErrorMessage = "Please Enter Password")]        
        [DataType(DataType.Password)]
        public string password { get; set; }
    }
}