using System;
using System.Collections.Generic;
using UnityEngine;

public static class Observer
{
    private static Dictionary<string, Action<object[]>> listeners = new Dictionary<string, Action<object[]>>();
    public static void Subscribe(string eventName, Action<object[]> listener)
    {
        Debug.Log($"Subscribing to event: {eventName}");
        if (!listeners.ContainsKey(eventName))
        {
            listeners[eventName] = listener;
        }
        else
        {
            listeners[eventName] += listener;
        }
    }

    public static void Notify(string eventName, object[] data)
    {
        if (listeners.ContainsKey(eventName))
        {
            Debug.Log($"Event: {eventName} triggered with data: {string.Join(", ", data)}");
            listeners[eventName]?.Invoke(data);
            return;
        }
        Debug.Log($"Event: {eventName} has no listeners.");

    }

    public static void Unsubscribe(string eventName, Action<object[]> listener)
    {
        if (listeners.ContainsKey(eventName))
        {
            listeners[eventName] -= listener;
        }
    }
}