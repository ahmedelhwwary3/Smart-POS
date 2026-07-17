using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Helpers
{
    public static class ControlWalker
    {
        public static IEnumerable<Control> Walk(Control root)
        { 
            yield return root;                              //                   parent
            foreach (Control child in root.Controls)        //          ch1 ________|________ ch2
            {                                               //           |                     |
                var nestedChildren = Walk(child);           //        ___|_____________________|___
                foreach (var nestedChild in nestedChildren) //      ch1.1  ch1.2            ch2.1  ch2.2
                {
                    yield return nestedChild;
                }
            }
        }
    }
}
