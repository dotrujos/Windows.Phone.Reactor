using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Windows.Phone.Reactor;

namespace HelloWorld.Components
{
    public class HelloWorldComponent : Component
    {
        public override Element Render()
        {
            State<int> count = UseState(0);
            State<string> name = UseState("");

            return VStack(
                TextBlock("Hello World!")
                    .FontSize(40),

                HStack(
                    TextBlock("This is my "),
                    TextBlock("first Reactor App!!!!")
                )
                    .Margin(new Thickness(20)),

                TextBlock("Counter: " + count.Value),

                HStack(
                    Button("+1", delegate { count.Set(count.Value + 1); }),
                    Button("-1", delegate { count.Set(count.Value - 1); })
                ),
                
                TextBlock("Your name is: " + name.Value),
                TextBox(name.Value, delegate(string text) { name.Set(text); }));
        }
    }
}
