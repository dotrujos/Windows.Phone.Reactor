using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Windows.Phone.Reactor.Reconciliation
{
    /// <summary>
    /// Patching of a control that survived the render pass: only the props that actually
    /// changed are written, and children are matched slot by slot.
    /// </summary>
    public partial class Reconciler
    {
        private void UpdateProps(FrameworkElement control, ControlElement oldCe, ControlElement newCe)
        {
            _events.BeginUpdate(control);
            try
            {
                foreach (KeyValuePair<string, object> kv in newCe.Props)
                {
                    if (_events.IsEventProp(kv.Key))
                    {
                        _events.Bind(control, kv.Key, kv.Value);
                        continue;
                    }

                    object oldValue;
                    bool existed = oldCe.Props.TryGetValue(kv.Key, out oldValue);

                    if (existed && Equals(oldValue, kv.Value))
                        continue;

                    _properties.Write(control, kv.Key, kv.Value);
                }

                DropRemovedEvents(control, oldCe, newCe);
            }
            finally
            {
                _events.EndUpdate(control);
            }
        }

        // An element may stop carrying an event it used to have. The subscription stays,
        // but it must no longer reach the handler from the previous render.
        private void DropRemovedEvents(FrameworkElement control, ControlElement oldCe, ControlElement newCe)
        {
            foreach (KeyValuePair<string, object> kv in oldCe.Props)
            {
                if (!_events.IsEventProp(kv.Key))
                    continue;

                if (newCe.Props.ContainsKey(kv.Key))
                    continue;

                _events.Clear(control, kv.Key);
            }
        }

        private void UpdateChildren(FrameworkElement control, ControlElement oldCe, ControlElement newCe)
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
            {
                FrameworkElement removed = panel.Children[i] as FrameworkElement;
                Element removedElement = i < oldCe.Children.Count ? oldCe.Children[i] : null;

                panel.Children.RemoveAt(i);
                Unmount(removedElement, removed);
            }
        }
    }
}
