using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Phone.Reactor.Navigation;

namespace Windows.Phone.Reactor
{
    /// <summary>
    /// What the reconciler hands to every component it renders: how to ask for a new
    /// render, and the navigator the component can drive. There is one context per
    /// navigation entry, so a page sitting below the top of the stack schedules its own
    /// render instead of the one currently on screen.
    /// </summary>
    public class RenderContext
    {
        public Action RequestRender;
        public Navigator Navigation;
    }
}
