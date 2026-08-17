using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Windows.Phone.Reactor.Reconciliation
{
    /// <summary>
    /// Bridges XAML events and the delegates carried by the element tree. A control is
    /// subscribed the first time a given event is bound to it, and the delegate is looked
    /// up on every dispatch, so later renders can swap, drop or restore the handler
    /// without ever touching the subscription. Releasing a control makes its
    /// subscriptions a no-op for good.
    ///
    /// Adding an event means adding a case here and nowhere else.
    /// </summary>
    internal class EventBinder
    {
        private const string ClickEvent = "Click";
        private const string TextChangedEvent = "TextChanged";

        private Dictionary<FrameworkElement, Dictionary<string, object>> _handlers =
            new Dictionary<FrameworkElement, Dictionary<string, object>>();

        // Controls whose props are being written by the reconciler right now. Their own
        // change notifications are echoes of that write, not user input.
        private HashSet<FrameworkElement> _updating = new HashSet<FrameworkElement>();

        public bool IsEventProp(string propName)
        {
            return propName == ClickEvent || propName == TextChangedEvent;
        }

        /// <summary>
        /// Points an event at a handler, subscribing to the control the first time that
        /// event is seen. Safe to call on every render, and safe to call for an event that
        /// only appears on a later render.
        /// </summary>
        public void Bind(FrameworkElement control, string eventName, object handler)
        {
            Dictionary<string, object> byEvent = HandlersFor(control);
            bool subscribed = byEvent.ContainsKey(eventName);

            byEvent[eventName] = handler;

            if (!subscribed)
                Subscribe(control, eventName);
        }

        /// <summary>
        /// Drops the handler for an event that is no longer part of the element, without
        /// unsubscribing: the entry is kept, holding null, so that the event coming back on
        /// a later render rebinds instead of subscribing a second time.
        /// </summary>
        public void Clear(FrameworkElement control, string eventName)
        {
            Dictionary<string, object> byEvent;
            if (!_handlers.TryGetValue(control, out byEvent))
                return;

            if (byEvent.ContainsKey(eventName))
                byEvent[eventName] = null;
        }

        private void Subscribe(FrameworkElement control, string eventName)
        {
            if (eventName == ClickEvent)
            {
                ButtonBase button = control as ButtonBase;
                if (button == null)
                    return;

                button.Click += delegate(object sender, RoutedEventArgs e)
                {
                    Action target = Lookup(control, ClickEvent) as Action;
                    if (target != null)
                        target();
                };
            }
            else if (eventName == TextChangedEvent)
            {
                TextBox textBox = control as TextBox;
                if (textBox == null)
                    return;

                textBox.TextChanged += delegate(object sender, TextChangedEventArgs e)
                {
                    if (_updating.Contains(control))
                        return;

                    Action<string> target = Lookup(control, TextChangedEvent) as Action<string>;
                    if (target != null)
                        target(((TextBox)sender).Text);
                };
            }
        }

        // Discards the subscription bookkeeping along with the handlers, which is only safe
        // because a released control is never mounted again: Mount always builds a new one.
        public void Release(FrameworkElement control)
        {
            _handlers.Remove(control);
            _updating.Remove(control);
        }

        public void BeginUpdate(FrameworkElement control)
        {
            _updating.Add(control);
        }

        public void EndUpdate(FrameworkElement control)
        {
            _updating.Remove(control);
        }

        // An entry exists for every event this control is subscribed to, so its presence
        // is what tells Bind whether the subscription still has to be made.
        private Dictionary<string, object> HandlersFor(FrameworkElement control)
        {
            Dictionary<string, object> byEvent;

            if (!_handlers.TryGetValue(control, out byEvent))
            {
                byEvent = new Dictionary<string, object>();
                _handlers.Add(control, byEvent);
            }

            return byEvent;
        }

        private object Lookup(FrameworkElement control, string eventName)
        {
            Dictionary<string, object> byEvent;
            if (!_handlers.TryGetValue(control, out byEvent))
                return null;

            object handler;
            if (!byEvent.TryGetValue(eventName, out handler))
                return null;

            return handler;
        }
    }
}
