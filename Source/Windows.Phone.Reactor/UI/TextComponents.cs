using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Windows.Phone.Reactor.UI
{
    public abstract class TextComponents : StackComponents
    {
        protected ControlElement TextBlock(string text)
        {
            ControlElement el = new ControlElement();
            el.ControlType = typeof(TextBlock);
            el.Props.Add("Text", text);
            return el;
        }

        protected ControlElement Button(string text, Action onClick)
        {
            ControlElement el = new ControlElement();
            el.ControlType = typeof(Button);
            el.Props.Add("Content", text);
            el.Props.Add("Click", onClick);
            return el;
        }

        protected ControlElement TextBox(string text, Action<string> onTextChanged)
        {
            ControlElement el = new ControlElement();
            el.ControlType = typeof(TextBox);
            el.Props.Add("Text", text);
            el.Props.Add("TextChanged", onTextChanged);
            return el;
        }
    }
}
