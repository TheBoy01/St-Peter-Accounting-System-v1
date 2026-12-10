using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Transitions;

namespace SPASv1.Utilities
{
    public class PanelAnimation
    {
        public static void ShowAnimation(Panel _panel, int _height)
        {
            _panel.Height = 0;
            _panel.Visible = true;

            Transition _transition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));
            _transition.add(_panel, "Height", _height);
            _transition.run();
        }

        public static void HideAnimation(Panel _panel)
        {
            if (_panel.Height > 0)
            {
                Transition _transition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));
                _transition.add(_panel, "Height", 0);
                _transition.run();
            }
        }
    }
}
