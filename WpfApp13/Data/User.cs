using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp13.Data
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public List<User> Friend = new();
        public List<User> BlackList = new();


        public override string ToString()
        {
            return Name + " " + Age + "лет";
        }
    }
}
