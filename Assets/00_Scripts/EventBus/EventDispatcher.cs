using System.Collections.Generic;
using UnityEngine;

public class EventDispatcher : MonoBehaviour
{
    void Update()
    {
        EventMapping.HandlePendingMappings();
    }
}