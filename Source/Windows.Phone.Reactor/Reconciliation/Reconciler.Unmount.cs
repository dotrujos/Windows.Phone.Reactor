using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Windows.Phone.Reactor.Reconciliation
{
    /// <summary>
    /// Release of a subtree that is leaving the visual tree.
    /// </summary>
    public partial class Reconciler
    {
        /// <summary>
        /// Components let go of their hooks and every control drops out of the event
        /// registry. Either argument may be null; whichever one is available drives the
        /// walk, so a subtree can still be released when its element tree is unknown.
        ///
        /// Public because a whole page can be dropped from outside a render pass, when it
        /// leaves the navigation stack.
        /// </summary>
        public void Unmount(Element element, FrameworkElement control)
        {
            Component component = element as Component;
            if (component != null)
            {
                Element rendered = component.Rendered;
                component.Unmount();
                Unmount(rendered, control);
                return;
            }

            if (control == null)
                return;

            _events.Release(control);

            Panel panel = control as Panel;
            if (panel == null)
                return;

            ControlElement ce = element as ControlElement;

            for (int i = 0; i < panel.Children.Count; i++)
            {
                Element childElement = ce != null && i < ce.Children.Count ? ce.Children[i] : null;
                Unmount(childElement, panel.Children[i] as FrameworkElement);
            }

            // Detaches the children from their parent so that a handler still holding on
            // to one of them cannot keep the whole discarded subtree alive.
            panel.Children.Clear();
        }
    }
}
