using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SPASv1.Forms;
using SPASv1.Forms.AP;
using SPASv1.Forms.AR;
using SPASv1.Forms.ActionFrm;

namespace SPASv1
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogIn());
        }
    }
}
