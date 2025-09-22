using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssertThatDemo
{
    public class LoginClass
    {
        public string Login(string user, string pwd)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pwd))
            {
                return "user or  password is null";
            }
            else if(user=="Admin" && pwd == "admin")
            {
                return "Welcome admin";
            }
            else
                return "Invalid user and pwd";
        }
    }
}