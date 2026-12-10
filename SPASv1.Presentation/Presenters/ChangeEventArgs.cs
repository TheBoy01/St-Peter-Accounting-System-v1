using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Presentation.Presenter
{
   public class ChangeEventArgs : EventArgs
   {
       public string Message { get; set; }
       public bool Success { get; set; }
   }

   public class Notification
   {
       public EventHandler<ChangeEventArgs> Change;

       public void NotifyInterface(string message, bool issuccess)
       {
           OnChange(new ChangeEventArgs { Message = message, Success = issuccess });
       }

       private void OnChange(ChangeEventArgs e)
       {
           if (Change != null)
           {
               Change(this, e);
           }
       }
   }

}
