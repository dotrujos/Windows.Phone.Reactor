using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Windows.Phone.Reactor.Navigation
{
    /// <summary>
    /// One page on the stack: the component describing it, the control tree currently
    /// realised for it, and the context its render passes run under.
    ///
    /// Pages below the top stay mounted. Going back therefore restores what the user left
    /// behind — scroll offset, caret, half-filled text boxes — instead of rebuilding the
    /// page from scratch the way a XAML page revisited through the back stack would.
    /// </summary>
    public class NavigationEntry
    {
        public Component Page { get; private set; }

        internal FrameworkElement Control;
        internal RenderContext Context = new RenderContext();

        internal NavigationEntry(Component page)
        {
            Page = page;
        }
    }
}
