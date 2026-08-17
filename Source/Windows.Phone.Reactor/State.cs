using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows.Phone.Reactor
{
    public abstract class Hook
    {
        internal Action RequestRender;
    }

    public class State<T> : Hook
    {
        public T Value { get; set; }

        public void Set(T value)
        {
            if (EqualityComparer<T>.Default.Equals(Value, value))
                return;

            Value = value;

            if (RequestRender != null)
            {
                RequestRender.Invoke();
            }
        }
    }
}
