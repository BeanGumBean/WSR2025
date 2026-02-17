using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFTRAIN4.Manager
{
    public class ClassWorker
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public System.DateTime DateOfBirth { get; set; }
        public string Post { get; set; }
        public string Subdivision { get; set; }
        public string Cabinet { get; set; }
        public Nullable<bool> Fired { get; set; }
    }
}
