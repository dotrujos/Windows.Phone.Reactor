using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows.Phone.Reactor.Navigation
{
    /// <summary>
    /// The page stack. A page is a plain component, and navigating means handing over an
    /// instance of it, so arguments are ordinary constructor arguments and nothing has to
    /// be registered, mapped or spelled as a URI:
    ///
    ///     Navigation.Push(new DetailsComponent(order));
    ///
    /// The phone's navigation model maps onto it like this:
    ///
    ///     NavigationService.Navigate(uri)      Push
    ///     hardware Back                        Pop, whose result is the e.Cancel
    ///                                          the page's OnBackKeyPress needs
    ///     Navigate + RemoveBackEntry           Replace, for splash and sign-in pages
    ///                                          that Back must skip over
    ///     back to the first page               PopToRoot
    ///     relaunch from the tile, deep link,   ResetTo
    ///     URI or file association
    ///
    /// Resuming from dormant needs nothing: the stack is still in memory. Resuming from
    /// tombstoning does, and is not handled yet.
    /// </summary>
    public class Navigator
    {
        private List<NavigationEntry> _stack = new List<NavigationEntry>();

        // Pages that still own a control tree, including one on its way out. A component
        // instance can only back a single page: it carries the rendered tree of that page.
        private List<Component> _live = new List<Component>();

        private INavigationHost _host;

        internal Navigator(INavigationHost host)
        {
            _host = host;
        }

        /// <summary>How many pages are on the stack, the current one included.</summary>
        public int Depth
        {
            get { return _stack.Count; }
        }

        public bool CanGoBack
        {
            get { return _stack.Count > 1; }
        }

        public Component Current
        {
            get { return _stack.Count == 0 ? null : _stack[_stack.Count - 1].Page; }
        }

        public void Push(Component page)
        {
            if (page == null)
                throw new ArgumentNullException("page");

            if (_live.Contains(page))
            {
                throw new ArgumentException(
                    "This component is already showing as a page. Navigate to a new instance instead of reusing one.",
                    "page");
            }

            NavigationEntry entry = new NavigationEntry(page);
            _stack.Add(entry);
            _live.Add(page);

            _host.Show(entry);
        }

        /// <summary>
        /// Goes back one page, keeping it as the user left it. Returns false when there is
        /// nothing to go back to — which is exactly the answer the hardware Back button
        /// needs in order to let the app close, as certification requires.
        /// </summary>
        public bool Pop()
        {
            if (!CanGoBack)
                return false;

            NavigationEntry leaving = Detach(_stack.Count - 1);

            _host.Show(_stack[_stack.Count - 1]);
            ReleaseEntry(leaving);

            return true;
        }

        /// <summary>
        /// Goes back to the first page in one step, dropping everything in between.
        /// </summary>
        public bool PopToRoot()
        {
            if (!CanGoBack)
                return false;

            List<NavigationEntry> leaving = new List<NavigationEntry>();

            while (_stack.Count > 1)
                leaving.Add(Detach(_stack.Count - 1));

            _host.Show(_stack[0]);
            ReleaseAll(leaving);

            return true;
        }

        /// <summary>
        /// Swaps the current page for another one without growing the stack, so Back skips
        /// over the page that was showing. This is the splash or sign-in case, where the
        /// phone equivalent is navigating and then calling RemoveBackEntry.
        /// </summary>
        public void Replace(Component page)
        {
            if (page == null)
                throw new ArgumentNullException("page");

            NavigationEntry leaving = _stack.Count > 0 ? Detach(_stack.Count - 1) : null;

            Push(page);

            if (leaving != null)
                ReleaseEntry(leaving);
        }

        /// <summary>
        /// Throws the whole stack away and starts over from a single page, leaving Back
        /// with nowhere to go. This is what a relaunch from the tile and a deep link into
        /// the app both need.
        /// </summary>
        public void ResetTo(Component page)
        {
            if (page == null)
                throw new ArgumentNullException("page");

            List<NavigationEntry> leaving = new List<NavigationEntry>();

            while (_stack.Count > 0)
                leaving.Add(Detach(_stack.Count - 1));

            Push(page);
            ReleaseAll(leaving);
        }

        // Pages are always taken off the stack before the incoming one is shown, and only
        // released afterwards: the screen is never handed a torn-down control tree.
        private NavigationEntry Detach(int index)
        {
            NavigationEntry entry = _stack[index];
            _stack.RemoveAt(index);
            return entry;
        }

        private void ReleaseAll(List<NavigationEntry> entries)
        {
            for (int i = 0; i < entries.Count; i++)
                ReleaseEntry(entries[i]);
        }

        private void ReleaseEntry(NavigationEntry entry)
        {
            _live.Remove(entry.Page);
            _host.Release(entry);
        }
    }
}
