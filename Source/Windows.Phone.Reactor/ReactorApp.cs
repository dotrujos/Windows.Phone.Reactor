using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Windows.Phone.Reactor
{
    public class ReactorApp
    {
        private static Reconciler _reconciler = new Reconciler();
        private static Component _root;
        private static ContentControl _host;

        public static void Run(Component rootComponent, ContentControl host)
        {
            _root = rootComponent;
            _host = host;
            _root.RequestRender = RenderCycle;
            RenderCycle();
        }

        private static void RenderCycle()
        {
            _root.HookIndex = 0;
            Element tree = _root.Render();
            _host.Content = _reconciler.Mount(tree);
        }
    }
}
