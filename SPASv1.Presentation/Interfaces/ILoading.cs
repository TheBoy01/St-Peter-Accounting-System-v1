using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Presentation.Interfaces
{
    public interface ILoading
    {
        String LoadingMessage { set; }
        int LoadingValue { get; set; }
    }
}
