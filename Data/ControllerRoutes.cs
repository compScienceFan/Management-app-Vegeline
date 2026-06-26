using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Isuv.ManagementApp.Data
{
    public static class ControllerRoutes
    {
        public static class User
        {
            public const string Base = "api/User/";

            public const string SSPI_Login_suffix = "sspi/login";
            public const string SSPI_Login_full = Base + SSPI_Login_suffix;
        }
    }
}
