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
    /// Creation of a live control for an element that has no counterpart in the previous tree.
    /// </summary>
    public partial class Reconciler
    {
        private FrameworkElement Mount(ControlElement ce)
        {
            FrameworkElement control = (FrameworkElement)Activator.CreateInstance(ce.ControlType);

            foreach (KeyValuePair<string, object> kv in ce.Props)
            {
                if (_events.IsEventProp(kv.Key))
                {
                    _events.Bind(control, kv.Key, kv.Value);
                    continue;
                }

                _properties.Write(control, kv.Key, kv.Value);
            }

            Panel panel = control as Panel;
            if (panel != null)
            {
                foreach (Element child in ce.Children)
                    panel.Children.Add(Reconcile(null, child, null));
            }

            return control;
        }
    }
}
