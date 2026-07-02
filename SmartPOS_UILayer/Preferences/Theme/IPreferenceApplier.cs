using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme
{
    public interface IPreferenceApplier
    {
        void Apply(Control control);
    }
}
