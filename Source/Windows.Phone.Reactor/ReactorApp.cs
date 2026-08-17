using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Windows.Phone.Reactor.Navigation;
using Windows.Phone.Reactor.Reconciliation;

namespace Windows.Phone.Reactor
{
    /// <summary>
    /// Drives the app: owns the reconciler, the page stack and the control that pages are
    /// shown in. Every page renders through the same reconciler, so the reflection cache
    /// is shared, but each one keeps its own context and its own control tree.
    /// </summary>
    public class ReactorApp : INavigationHost
    {
        private Reconciler _reconciler = new Reconciler();
        private Navigator _navigation;
        private ContentControl _host;
        private bool _rendering;

        public ReactorApp()
        {
            _navigation = new Navigator(this);
        }

        public Navigator Navigation
        {
            get { return _navigation; }
        }

        public void Run(Component rootComponent, ContentControl host)
        {
            if (rootComponent == null)
                throw new ArgumentNullException("rootComponent");

            if (host == null)
                throw new ArgumentNullException("host");

            _host = host;
            _navigation.ResetTo(rootComponent);
        }

        /// <summary>
        /// Goes back one page. Wire it to the hardware Back button:
        /// <code>e.Cancel = app.GoBack();</code>
        /// A false result means the stack is at its first page and the app should close.
        /// </summary>
        public bool GoBack()
        {
            return _navigation.Pop();
        }

        void INavigationHost.Show(NavigationEntry entry)
        {
            if (entry.Context.RequestRender == null)
            {
                NavigationEntry target = entry;

                entry.Context.Navigation = _navigation;
                entry.Context.RequestRender = delegate { Render(target); };
            }

            Render(entry);
        }

        void INavigationHost.Release(NavigationEntry entry)
        {
            if (entry.Control == null)
                return;

            _reconciler.Unmount(entry.Page, entry.Control);
            entry.Control = null;
        }

        private void Render(NavigationEntry entry)
        {
            if (_host == null)
                throw new InvalidOperationException("Run must be called before navigating.");

            if (_rendering)
            {
                throw new InvalidOperationException(
                    "A render pass is already running. Change state or navigate from an event handler, not from Render().");
            }

            _rendering = true;
            try
            {
                _reconciler.Context = entry.Context;

                // A null previous element is what tells the reconciler to mount: an entry
                // that has no control yet has never been rendered.
                Element previous = entry.Control == null ? null : entry.Page;

                entry.Control = _reconciler.Reconcile(previous, entry.Page, entry.Control);
            }
            finally
            {
                _rendering = false;
            }

            // Pages below the top can still render on their own; only the top one shows.
            if (!ReferenceEquals(_navigation.Current, entry.Page))
                return;

            if (!ReferenceEquals(_host.Content, entry.Control))
                _host.Content = entry.Control;
        }
    }
}
