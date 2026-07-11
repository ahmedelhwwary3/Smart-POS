using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Preference
{
    public interface IPreferenceApplier
    {
        void Apply(Control control); 
    }
}
