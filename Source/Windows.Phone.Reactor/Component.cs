using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Phone.Reactor.Navigation;
using Windows.Phone.Reactor.UI;

namespace Windows.Phone.Reactor
{
    public abstract class Component : TextComponents
    {
        internal List<Hook> Hooks = new List<Hook>();
        internal int HookIndex;
        internal RenderContext Context;
        internal Element Rendered;

        public abstract Element Render();

        /// <summary>
        /// The page stack this component is rendering inside of. Null before the first
        /// render, and null again once the component has left the tree.
        /// </summary>
        protected Navigator Navigation
        {
            get { return Context == null ? null : Context.Navigation; }
        }

        public Component WithKey(string key)
        {
            Key = key;
            return this;
        }

        internal Element RenderTree()
        {
            HookIndex = 0;
            return Render();
        }

        // A new instance is created on every render pass, so the surviving
        // instance hands its hooks over to the one describing the same slot.
        internal void AdoptStateFrom(Component previous)
        {
            Hooks = previous.Hooks;

            for (int i = 0; i < Hooks.Count; i++)
                Hooks[i].RequestRender = OnStateChanged;
        }

        // Leaving the tree: stale references to a hook must no longer be able
        // to schedule a render for a component that is no longer on screen.
        internal void Unmount()
        {
            for (int i = 0; i < Hooks.Count; i++)
                Hooks[i].RequestRender = null;

            Context = null;
            Rendered = null;
        }

        protected State<T> UseState<T>(T initial)
        {
            int index = HookIndex++;

            if (Hooks.Count <= index)
            {
                State<T> newState = new State<T>();
                newState.Value = initial;
                newState.RequestRender = OnStateChanged;
                Hooks.Add(newState);
            }

            return (State<T>)Hooks[index];
        }

        private void OnStateChanged()
        {
            if (Context != null && Context.RequestRender != null)
                Context.RequestRender.Invoke();
        }
    }
}
