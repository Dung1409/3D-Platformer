using System;
using System.Collections.Generic;
public static class EventMapping
{
    private static readonly Dictionary<string, Action<object>> actions = new();
    private static readonly Dictionary<string, EventMessage> events = new();
    private static readonly Queue<(EventMessage, Action<object>)> pendingMappings = new();
    public static void MapEventToAction(EventMessage evt, Action<object> action)
    {
        pendingMappings.Enqueue((evt, action));
    }

    public static void PublishEvent(string key, EventMessage evt)
    {
        if (actions.TryGetValue(key, out Action<object>? value))
        {
            MapEventToAction(evt, value);
            actions.Remove(key);
            return;
        }
        events[key] = evt;
    }

    public static void RegisterAction(string key, Action<object> action)
    {
        if (events.TryGetValue(key, out EventMessage? value))
        {
            MapEventToAction(value, action);
            actions.Remove(key);
            return;
        }
        actions[key] = action;
    }

    public static void HandlePendingMappings()
    {
        while (pendingMappings.Count > 0)
        {
            var (evt, action) = pendingMappings.Dequeue();
            action?.Invoke(evt.Data);
        }
    }
}