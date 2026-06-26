using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Isuv.ManagementApp.Data
{
    public static class UserRoleTranslation
    {
        public static string ToSlovenian(UserRole userRole)
        {
            switch (userRole)
            {
                case UserRole.None:
                    return "Brez pravic";
                case UserRole.Admin:
                    return "Admin";
                case UserRole.Modify:
                    return "Uporabnik";
                case UserRole.View:
                    return "Pregledovalec";
                default:
                    throw new NotSupportedException();
            }
        }

        public static string ToSlovenian(string userRole)
        {
            switch (userRole)
            {
                case nameof(UserRole.None):
                    return "Brez pravic";
                case nameof(UserRole.Admin):
                    return nameof(UserRole.Admin);
                case nameof(UserRole.Modify):
                    return "Uporabnik";
                case nameof(UserRole.View):
                    return "Pregledovalec";
                default:
                    throw new NotSupportedException();
            }
        }
    }

    public static class UserTypeTranslation
    {
        public static string ToSlovenian(UserType userType)
        {
            switch (userType)
            {
                case UserType.None:
                    return "Brez";
                case UserType.User:
                    return "Uporabnik";
                case UserType.Service:
                    return "Storitev";
                case UserType.Application:
                    return "Aplikacija";
                default:
                    throw new NotSupportedException();
            }
        }

        public static string ToSlovenian(string userType)
        {
            switch (userType)
            {
                case nameof(UserType.None):
                    return "Brez";
                case nameof(UserType.User):
                    return "Uporabnik";
                case nameof(UserType.Service):
                    return "Storitev";
                case nameof(UserType.Application):
                    return "Aplikacija";
                default:
                    throw new NotSupportedException();
            }
        }
    }
}
