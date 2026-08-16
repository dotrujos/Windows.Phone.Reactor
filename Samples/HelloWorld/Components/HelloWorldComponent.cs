using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Phone.Reactor;

namespace HelloWorld.Components
{
    public class HelloWorldComponent : Component
    {
        public override Element Render()
        {
            return VStack(
                TextBlock("Hello World!").FontSize(40),
                HStack(
                    TextBlock("This is my "),
                    TextBlock("first Reactor App!!!!")
                ));
        }
    }
}
