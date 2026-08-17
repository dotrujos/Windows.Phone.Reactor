using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Windows.Phone.Reactor.Reconciliation
{
    /// <summary>
    /// Walks the element tree produced by a render pass against the tree of the previous
    /// pass and patches the live controls so that they match. This file holds the decision
    /// of what happens to a slot; the mount, update and unmount steps live alongside it.
    /// </summary>
    public partial class Reconciler
    {
        private EventBinder _events = new EventBinder();
        private PropertyWriter _properties = new PropertyWriter();

        /// <summary>
        /// Handed to every component rendered from here on. The app swaps it before each
        /// pass so that components end up holding the context of the page they belong to.
        /// </summary>
        public RenderContext Context;

        public FrameworkElement Reconcile(Element oldElement, Element newElement, FrameworkElement existingControl)
        {
            Component newComponent = newElement as Component;
            if (newComponent != null)
                return ReconcileComponent(oldElement, newComponent, existingControl);

            ControlElement newCe = newElement as ControlElement;
            if (newCe == null)
                throw new NotSupportedException("Unsupported element type.");

            ControlElement oldCe = oldElement as ControlElement;

            if (existingControl == null || oldCe == null || oldCe.ControlType != newCe.ControlType || !IsSameKey(oldCe, newCe))
            {
                Unmount(oldElement, existingControl);
                return Mount(newCe);
            }

            UpdateProps(existingControl, oldCe, newCe);
            UpdateChildren(existingControl, oldCe, newCe);

            return existingControl;
        }

        private FrameworkElement ReconcileComponent(Element oldElement, Component newComponent, FrameworkElement existingControl)
        {
            Component oldComponent = oldElement as Component;

            bool mounting = existingControl == null
                || oldComponent == null
                || oldComponent.GetType() != newComponent.GetType()
                || !IsSameKey(oldComponent, newComponent);

            if (mounting)
            {
                // Whatever occupied this slot is not coming back.
                Unmount(oldElement, existingControl);
            }
            else
            {
                newComponent.AdoptStateFrom(oldComponent);
            }

            newComponent.Context = Context;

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
    }
}
