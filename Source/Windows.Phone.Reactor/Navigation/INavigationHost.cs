using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows.Phone.Reactor.Navigation
{
    /// <summary>
    /// What the navigator needs from whoever owns the screen. Keeps the stack itself free
    /// of any knowledge of rendering, controls or the phone frame.
    /// </summary>
    internal interface INavigationHost
    {
        /// <summary>Renders the entry, mounting it if needed, and puts it on screen.</summary>
        void Show(NavigationEntry entry);

        /// <summary>Tears the entry's control tree down; it will not be shown again.</summary>
        void Release(NavigationEntry entry);
    }
}
