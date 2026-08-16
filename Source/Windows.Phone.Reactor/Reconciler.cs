using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Windows.Phone.Reactor
{
    public class Reconciler
    {
        public FrameworkElement Mount(Element element)
        {
            ControlElement ce = element as ControlElement;
            if (ce == null)
                throw new NotSupportedException("Unsupported element type.");

            FrameworkElement control = (FrameworkElement)Activator.CreateInstance(ce.ControlType);
            foreach (KeyValuePair<string, object> kv in ce.Props)
            {
                PropertyInfo prop = control.GetType().GetProperty(kv.Key);
                if (prop != null && prop.CanWrite)
                    prop.SetValue(control, kv.Value);
            }

            Panel panel = control as Panel;
            if (panel != null)
            {
                foreach (Element child in ce.Children)
                {
                    panel.Children.Add(Mount(child));
                }
            }

            return control;
        }
    }
}
