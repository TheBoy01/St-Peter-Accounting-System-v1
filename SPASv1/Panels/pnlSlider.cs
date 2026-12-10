using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Transitions;

namespace MetroPanelSlide.Panels
{
    public partial class pnlSlider : MetroFramework.Controls.MetroUserControl
    {
        private pnlSlider()
        {
            InitializeComponent();
        }

        public pnlSlider(Form owner)
            : this()
        {
            //InitializeComponent();
            this.Visible = false;

            _owner = owner;
            owner.Controls.Add(this);
            this.BringToFront();
            owner.Resize += owner_Resize;
            this.Click += pnlSlider_Click;

            ResizeForm();
        }

        void pnlSlider_Click(object sender, EventArgs e)
        {
            swipe(false);
        }

        public void minimize()
        {
            this.Visible = false;
        }

        public void swipe(bool show = true)
        {
            this.Visible = true;
            Transition _transasition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));
            _transasition.add(this, "Left", show ? 0 : this.Width);
            _transasition.run();

            while (this.Left != (show ? 0 : this.Width))
            {
                Application.DoEvents();
            }

            if (!show)
            {
                closed(new EventArgs());
                _owner.Resize -= owner_Resize;
                _owner.Controls.Remove(this);
                this.Hide();
            }
            else
            {
                _loaded = true;

                if (!_newTab)
                {
                    ResizeForm();
                }

                //shown(new EventArgs());
            }
        }

        public void NewTab()
        {
            this._newTab = true;
            this.Width = _owner.Width;
            this.Height = _owner.Height - 25;
            this.Location = new Point(_loaded ? 0 : _owner.Width, 20);
            this.swipe(true);
        }

        void owner_Resize(object sender, EventArgs e)
        {
            ResizeForm();
        }

        //This will determine the size of you panel
        //77 - is to remove the header and footer
        //50 - is for top position. You can change it depending on your design
        private void ResizeForm()
        {
            this.Width = _owner.Width;
            this.Height = _newTab ? _owner.Height - 25 : _owner.Height - 100;
            this.Location = new Point(_loaded ? 0 : _owner.Width, _newTab ? 20 : 80);
            //this.Hide();
        }
        
        //variables
        Form _owner = null;
        bool _loaded = false;
        bool _newTab = false;

        //events
        #region Events
        public event EventHandler Closed;
        public event EventHandler Shown;

        protected virtual void closed(EventArgs e)
        {
            EventHandler handler = Closed;

            if (handler != null) handler(this, e);
        }

        protected virtual void shown(EventArgs e)
        {
            EventHandler handler = Shown;

            if (handler != null) handler(this, e);
        }
        #endregion
    }
}
