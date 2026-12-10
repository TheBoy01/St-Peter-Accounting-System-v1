using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;

namespace SPASv1.Presentation.Interfaces
{
    public interface IMsgBox
    {
        void GetMessage(object sender, ChangeEventArgs e);
    }
}
