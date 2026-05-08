using System;
using System.Collections.Generic;

public static class ActionBus
{

    public static void Register(string key, Action<object> action)
    {
       EventMapping.RegisterAction(key, action);
    }

   
}