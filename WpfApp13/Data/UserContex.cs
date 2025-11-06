using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp13.Data
{
    public class UserContex
    {
        public static List<User> Users { get; set; }
        = new()
        {
            new User()
            {
                Id = 1,
                Login = "111",
                Password = "111",
                Name = "111",
                Age = 12
            },
             new User()
            {
                Id = 2,
                Login = "222",
                Password = "222",
                Name = "222",
                Age = 12
            },
              new User()
            {
                Id = 3,
                Login = "333",
                Password = "333",
                Name = "333",
                Age = 12
            },
               new User()
            {
                Id = 4,
                Login = "444",
                Password = "444",
                Name = "444",
                Age = 12
            },
        };

        public static User CurrentUser = new();
    
    
    }
}
