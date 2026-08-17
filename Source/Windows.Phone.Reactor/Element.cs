using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Windows.Phone.Reactor
{
    public abstract class Element
    {
        public string Key { get; set; }
    }

    public class ControlElement : Element
    {
        public Type ControlType { get; set; }
        public Dictionary<string, object> Props { get; set; }
        public List<Element> Children { get; set; }

        public ControlElement()
        {
            Props = new Dictionary<string, object>();
            Children = new List<Element>();
        }

        public ControlElement WithKey(string key)
        {
            Key = key;
            return this;
        }

        public ControlElement FontSize(int size)
        {
            Props.Add("FontSize", size);
            return this;
        }

        public ControlElement Margin(Thickness margin)
        {
            Props.Add("Margin", margin);
            return this;
        }
    }
}
