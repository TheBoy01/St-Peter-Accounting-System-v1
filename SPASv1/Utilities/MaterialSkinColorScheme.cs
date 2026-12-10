using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MaterialSkin;

namespace SPASv1.Utilities
{
    public class MaterialSkinColorScheme
    {
        public static void MaterialColorScheme()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(Primary.Grey50, Primary.Grey50, Primary.Grey50, Accent.Orange400, TextShade.BLACK);
        }
    }
}
