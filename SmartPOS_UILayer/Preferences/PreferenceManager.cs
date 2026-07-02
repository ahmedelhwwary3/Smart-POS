 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartPOS_UILayer.Preferences.Helpers;
using SmartPOS_UILayer.Preferences.Theme;

namespace SmartPOS_UILayer.Preferences
{
    public class PreferenceManager  
    {
        private readonly IEnumerable<IPreferenceApplier> _appliers;
        public PreferenceManager(IEnumerable<IPreferenceApplier>appliers)
        {
            _appliers = appliers;
        }
        public void Apply(Form form)
        {
            var controls = ControlWalker.Walk(form);
            foreach (Control control in controls)
            {
                foreach (var applier in _appliers)
                {
                    applier.Apply(control);
                }
            } 
        }
    }
}
