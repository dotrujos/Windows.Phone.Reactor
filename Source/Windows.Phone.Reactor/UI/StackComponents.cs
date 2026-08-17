using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Windows.Phone.Reactor.UI
{
    public abstract class StackComponents : Element
    {
        protected ControlElement VStack(params Element[] children)
        {
            ControlElement el = new ControlElement();
            el.ControlType = typeof(StackPanel);
            el.Props.Add("Orientation", Orientation.Vertical);
            el.Children.AddRange(children);
            return el;
        }

        protected ControlElement HStack(params Element[] children)
        {
            ControlElement el = new ControlElement();
            el.ControlType = typeof(StackPanel);
            el.Props.Add("Orientation", Orientation.Horizontal);
            el.Children.AddRange(children);
            return el;
        }
    }
}
