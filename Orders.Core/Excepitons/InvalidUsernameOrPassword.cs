using System;
using System.Collections.Generic;
using System.Text;

namespace Orders.Core.Excepitons
{
    public class InvalidUsernameOrPassword : Exception
    {
        public InvalidUsernameOrPassword():base("Invalid Username Or Password")
        {
            
        }
    }
}
