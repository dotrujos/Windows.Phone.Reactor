using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Phone.Reactor;

namespace NavigationExample.Components
{
    public class FirstComponent : Component
    {
        public override Element Render()
        {
            State<string> name = UseState("");

            return VStack(
                TextBlock("Enter your name:"),
                TextBox(name.Value, delegate(string text) { name.Set(text); }),
                Button("Open second page", delegate
                {
                    Navigation.Push(new SecondComponent(name.Value));
                }));
        }
    }
}
