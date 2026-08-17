using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Windows.Phone.Reactor.Reconciliation
{
    /// <summary>
    /// Writes a prop onto a live control by name. Property lookup is cached per control
    /// type, since a render pass resolves the same handful of names over and over and
    /// reflection is not cheap on the phone.
    /// </summary>
    internal class PropertyWriter
    {
        private Dictionary<Type, Dictionary<string, PropertyInfo>> _cache =
            new Dictionary<Type, Dictionary<string, PropertyInfo>>();

        public void Write(FrameworkElement control, string name, object value)
        {
            PropertyInfo prop = Resolve(control.GetType(), name);
            if (prop == null)
                return;

            object current = prop.GetValue(control);
            if (Equals(current, value))
                return;

            prop.SetValue(control, value);
        }

        private PropertyInfo Resolve(Type controlType, string name)
        {
            Dictionary<string, PropertyInfo> byName;

            if (!_cache.TryGetValue(controlType, out byName))
            {
                byName = new Dictionary<string, PropertyInfo>();
                _cache.Add(controlType, byName);
            }

            PropertyInfo prop;
            if (byName.TryGetValue(name, out prop))
                return prop;

            prop = controlType.GetRuntimeProperty(name);

            if (prop != null && !prop.CanWrite)
                prop = null;

            // A miss is cached too: an unknown prop stays cheap instead of hitting
            // reflection on every single render.
            byName.Add(name, prop);

            return prop;
        }
    }
}
