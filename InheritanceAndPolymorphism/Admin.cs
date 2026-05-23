using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceAndPolymorphism
{
    internal class Admin : User
    {
        private string admin_name;

        public Admin(string name, string id, string password) : base(id, password)
        {
            admin_name = name;
        }

        public override void updatePassword(string newPassword)
        {
            user_password = newPassword;
        }

        public void updateAdminName(string newName)
        {
            admin_name = newName;
        }
    }
}
