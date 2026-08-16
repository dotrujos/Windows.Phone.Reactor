using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows.Phone.Reactor
{
    public class State<T>
    {
        public T Value { get; set; }

        internal Action RequestRender;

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
