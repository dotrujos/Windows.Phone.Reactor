using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Phone.Reactor.UI;

namespace Windows.Phone.Reactor
{
    public abstract class Component : TextComponents
    {
        public List<object> Hooks = new List<object>();
        public int HookIndex;
        public Action RequestRender;

        public abstract Element Render();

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
            if (RequestRender != null)
                RequestRender.Invoke();
        }
    }
}
