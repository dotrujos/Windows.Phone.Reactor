using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Windows.Phone.Reactor.UI
{
    public class TextComponents : StackComponents
    {
        protected ControlElement TextBlock(string text)
        {
            ControlElement el = new ControlElement();
            el.ControlType = typeof(TextBlock);
            el.Props.Add("Text", text);
            return el;
        }
    }
}
