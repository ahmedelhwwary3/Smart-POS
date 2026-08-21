using SmartPOS_UILayer.Global.Controls.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.Global.Controls
{
    public class ctrlSmartLabel : Label
    {
        private enSmartLabelStyle _smartStyle = enSmartLabelStyle.Primary;

        [Browsable(true)]
        [Category("Appearance")]
        [Description("Determines the visual style of the label.")]
        [DefaultValue(enSmartLabelStyle.Primary)]
        public enSmartLabelStyle SmartStyle
        {
            get => _smartStyle;
            set
            {
                _smartStyle = value; 
            }
        }

        private enSmartLabelFont _smartFont = enSmartLabelFont.BodyText;

        [Browsable(true)]
        [Category("Appearance")]
        [Description("Determines the font of the label.")]
        [DefaultValue(enSmartLabelFont.BodyText)]
        public enSmartLabelFont SmartFont
        {
            get => _smartFont;
            set
            {
                _smartFont = value;
            }
        }
    }
}
