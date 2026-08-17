using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Windows.Phone.Reactor
{
    public class Reconciler
    {
        private Dictionary<FrameworkElement, Dictionary<string, object>> _handlers =
            new Dictionary<FrameworkElement, Dictionary<string, object>>();

        private HashSet<FrameworkElement> _updating = new HashSet<FrameworkElement>();

        public Action RequestRender;

        public FrameworkElement Reconcile(Element oldElement, Element newElement, FrameworkElement existingControl)
        {
            Component newComponent = newElement as Component;
            if (newComponent != null)
                return ReconcileComponent(oldElement as Component, newComponent, existingControl);

            ControlElement newCe = newElement as ControlElement;
            if (newCe == null)
                throw new NotSupportedException("Unsupported element type.");

            ControlElement oldCe = oldElement as ControlElement;

            if (existingControl == null || oldCe == null || oldCe.ControlType != newCe.ControlType || !IsSameKey(oldCe, newCe))
                return Mount(newCe);

            UpdateProps(existingControl, oldCe, newCe);
            ReconcileChildren(existingControl, oldCe, newCe);

            return existingControl;
        }

        private FrameworkElement ReconcileComponent(Component oldComponent, Component newComponent, FrameworkElement existingControl)
        {
            bool mounting = existingControl == null
                || oldComponent == null
                || oldComponent.GetType() != newComponent.GetType()
                || !IsSameKey(oldComponent, newComponent);

            if (!mounting)
                newComponent.AdoptStateFrom(oldComponent);

            newComponent.RequestRender = RequestRender;

            // Read before rendering: on the root the old and new instance are the same object.
            Element oldRendered = mounting ? null : oldComponent.Rendered;

            newComponent.Rendered = newComponent.RenderTree();

            if (newComponent.Rendered == null)
                throw new NotSupportedException("A component must render an element.");

            return Reconcile(oldRendered, newComponent.Rendered, mounting ? null : existingControl);
        }

        private bool IsSameKey(Element oldElement, Element newElement)
        {
            return string.Equals(oldElement.Key, newElement.Key);
        }

        private FrameworkElement Mount(ControlElement ce)
        {
            FrameworkElement control = (FrameworkElement)Activator.CreateInstance(ce.ControlType);
            _handlers.Add(control, new Dictionary<string, object>());

            foreach (KeyValuePair<string, object> kv in ce.Props)
            {
                if (IsEvent(kv.Key))
                {
                    _handlers[control][kv.Key] = kv.Value;
                    AttachEvent(control, kv.Key);
                    continue;
                }

                SetProp(control, kv.Key, kv.Value);
            }

            Panel panel = control as Panel;
            if (panel != null)
            {
                foreach (Element child in ce.Children)
                    panel.Children.Add(Reconcile(null, child, null));
            }

            return control;
        }

        private void UpdateProps(FrameworkElement control, ControlElement oldCe, ControlElement newCe)
        {
            _updating.Add(control);
            try
            {
                foreach (KeyValuePair<string, object> kv in newCe.Props)
                {
                    if (IsEvent(kv.Key))
                    {
                        _handlers[control][kv.Key] = kv.Value;
                        continue;
                    }

                    object oldValue;
                    bool existed = oldCe.Props.TryGetValue(kv.Key, out oldValue);

                    if (existed && Equals(oldValue, kv.Value))
                        continue;

                    SetProp(control, kv.Key, kv.Value);
                }
            }
            finally
            {
                _updating.Remove(control);
            }
        }

        private void SetProp(FrameworkElement control, string name, object value)
        {
            PropertyInfo prop = control.GetType().GetRuntimeProperty(name);
            if (prop == null || !prop.CanWrite)
                return;

            object current = prop.GetValue(control);
            if (Equals(current, value))
                return;

            prop.SetValue(control, value);
        }

        private void ReconcileChildren(FrameworkElement control, ControlElement oldCe, ControlElement newCe)
        {
            Panel panel = control as Panel;
            if (panel == null)
                return;

            int newCount = newCe.Children.Count;

            for (int i = 0; i < newCount; i++)
            {
                Element oldChild = i < oldCe.Children.Count ? oldCe.Children[i] : null;
                FrameworkElement existingChild = i < panel.Children.Count
                    ? panel.Children[i] as FrameworkElement
                    : null;

                FrameworkElement newChild = Reconcile(oldChild, newCe.Children[i], existingChild);

                if (existingChild == null)
                    panel.Children.Add(newChild);
                else if (!ReferenceEquals(existingChild, newChild))
                    panel.Children[i] = newChild;
            }

            for (int i = panel.Children.Count - 1; i >= newCount; i--)
                panel.Children.RemoveAt(i);
        }

        private bool IsEvent(string propName)
        {
            return propName == "Click" || propName == "TextChanged";
        }

        private void AttachEvent(FrameworkElement control, string eventName)
        {
            if (eventName == "Click")
            {
                Button btn = control as Button;
                if (btn == null)
                    return;

                btn.Click += delegate(object s, RoutedEventArgs e)
                {
                    object h;
                    if (_handlers[control].TryGetValue("Click", out h) && h != null)
                        ((Action)h)();
                };
            }
            else if (eventName == "TextChanged")
            {
                TextBox tb = control as TextBox;
                if (tb == null)
                    return;

                tb.TextChanged += delegate(object s, TextChangedEventArgs e)
                {
                    if (_updating.Contains(control))
                        return;

                    object h;
                    if (_handlers[control].TryGetValue("TextChanged", out h) && h != null)
                        ((Action<string>)h)(((TextBox)s).Text);
                };
            }
        }
    }
}
