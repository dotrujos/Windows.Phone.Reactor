using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Phone.Reactor;

namespace NavigationExample.Components
{
    public class SecondComponent : Component
    {
        public string Name { get; set; }

        public SecondComponent(string name)
        {
            Name = name;
        }

        public override Element Render()
        {
            return VStack(
                TextBlock("Hello, " + Name + "!"));
        }
    }
}
