using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Behaviors
{
    public class DangerButtonBehavior : PrimaryButtonBehavior
    {
        public DangerButtonBehavior()
        {
            HoverColor = Color.FromArgb("#55FF3355");
            NormalColor = Color.FromArgb("#55FF3355");
            GlowColor = Color.FromArgb("#ffc2c2");
            //HoverColorProperty = Color.FromArgb("#FF00BFFF");
        }
    }
}
