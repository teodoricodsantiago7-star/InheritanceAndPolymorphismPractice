using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceAndPolymorphism
{
    internal class User
    {
        private string user_id;
        protected string user_password;

        public User(string id, string password)
        {
            user_id = id;
            user_password = password;
        }

        public bool verifyLogin(string id, string password)
        {
            return user_id == id && user_password == password;
        }

        public virtual void updatePassword(string newPassword)
        {
            user_password = newPassword;
        }
    }
}
