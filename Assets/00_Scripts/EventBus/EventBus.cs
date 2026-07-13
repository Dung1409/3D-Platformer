using System.Collections.Generic;

public static class EventBus
{

    public static void Publish(string key, object data)
    {
        EventMapping.PublishEvent(key, new EventMessage(data));
    }





}