using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;

namespace SPASv1.Utilities
{
    public class GlobalVar
    {
        public static TblUser TblUser;
        public static TblEmployee TblEmployee;
        public static RefCompany RefCompany;
        public static List<char> InvalidFileNamChar;
        public static List<string> UserModuleAccessList;
    }
}
