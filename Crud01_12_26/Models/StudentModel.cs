using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Crud01_12_26.Models
{
    public class StudentModel
    {
        public int Id { get; set; }
        public string name { get; set; }
        public string email { get; set; }

        public DateTime dob { get; set; }
    
        public string gender { get; set; }
        public string password { get; set; }
    }
}