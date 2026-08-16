using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Windows.Phone.Reactor
{
    public class ReactorApp
    {
        private Reconciler _reconciler = new Reconciler();
        private Component _root;
        private ContentControl _host;
        private Element _previousTree;
        private FrameworkElement _rootControl;

        public void Run(Component rootComponent, ContentControl host)
        {
            _root = rootComponent;
            _host = host;
            _root.RequestRender = RenderCycle;
            RenderCycle();
        }

        private void RenderCycle()
        {
            _root.HookIndex = 0;
            Element tree = _root.Render();

            FrameworkElement newControl = _reconciler.Reconcile(_previousTree, tree, _rootControl);

            if (!ReferenceEquals(newControl, _rootControl))
            {
                _rootControl = newControl;
                _host.Content = _rootControl;
            }

            _previousTree = tree;
        }
    }
}
