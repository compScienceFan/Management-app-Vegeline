using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Isuv.ManagementApp.Data
{
    public static class PageRoutes
    {
        public static class Home
        {
            public const string Title = "SISTEM";

            public const string Index = "";
            public const string DiskUsage = "DiskUsage";
            public const string Configuration = "Configuration";
        }

        public static class Tasks
        {
            private const string prefix = "Tasks/";

            public const string Title = "OPRAVILA";

            public const string History = prefix + "History";
            public const string Statistics = prefix + "Statistics";
            public const string Active = prefix + "Active";
        }

        public static class DataSources
        {
            private const string prefix = "DataSources/";

            public const string Title = "PODATKOVNI VIRI";

            public const string Overview = prefix + "Overview";
            public const string New = prefix + "New";
        }

        public static class Users
        {
            private const string prefix = "Users/";

            public const string Title = "UPORABNIKI";

            public const string RoleManagement = prefix + "RoleManagement";
            public const string Login = prefix + "Login";
        }
    }
}
