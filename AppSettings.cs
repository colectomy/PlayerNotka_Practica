using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace Player_Danilova
{

    public static class AppSettings
    {
        public static double GlobalOpacity = 1.0;
        public static bool IsDarkTheme = false;

        public static void ApplyThemeToControls(Control parent, bool isDark)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button btn)
                {
                    if (isDark)
                    {
                        btn.BackColor = Color.LightGray;
                        btn.ForeColor = Color.CadetBlue;
                    }
                    else
                    {
                        btn.BackColor = Color.White;
                        btn.ForeColor = Color.RosyBrown;
                    }
                }
                else if (c is CheckBox chk)
                {
                    if (isDark)
                    {
                        chk.BackColor = Color.LightGray; 
                        chk.ForeColor = Color.CadetBlue; 
                    }
                    else
                    {
                        chk.BackColor = Color.White;
                        chk.ForeColor = Color.RosyBrown;
                    }
                }
                else if (c is Label lbl)
                {
                    if (isDark)
                    {
                        lbl.BackColor = Color.LightGray;
                        lbl.ForeColor = Color.CadetBlue;
                    }
                    else
                    {
                        lbl.BackColor = Color.Transparent;
                        lbl.ForeColor = Color.RosyBrown;
                    }
                }
                else if (c is TrackBar tb)
                {
                    if (isDark)
                    {
                        tb.BackColor = Color.LightGray;
                        tb.ForeColor = Color.CadetBlue;
                    }
                    else
                    {
                        tb.BackColor = Color.White;
                        tb.ForeColor = Color.Black;
                    }
                }

                if (c.HasChildren)
                {
                    ApplyThemeToControls(c, isDark);
                }
            }
        }
    }
}