using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenter;

namespace SPASv1.Presentation.Interfaces
{
    public interface ILogInView
    {
        TblEmployee TblEmployee { get; set; }
        IList<TblUser> TblUserList { set; }
        void GetMessage(object sender, ChangeEventArgs e);
        TblUser TblUser { get; set; }
    }
}
