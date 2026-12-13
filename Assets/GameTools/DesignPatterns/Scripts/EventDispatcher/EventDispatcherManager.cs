using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameTools.DesignPatterns.EventDispatcher
{
    public class EventDispatcherManager
    {
        private Queue<Action> pendingEvents = new(8);
        public bool isExecuting = false;
        public int pendingEventCount=>pendingEvents.Count; 
        public void ExecuteEvent(Action action, bool clearPendingEvents = false)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            if (clearPendingEvents) pendingEvents.Clear();
            pendingEvents.Enqueue(action);
            if (isExecuting) return;
            isExecuting = true;
            try
            {
                while (pendingEvents.Count > 0)
                {
                    var next = pendingEvents.Dequeue();
                    try
                    {
                        next();
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                    }
                }
            }
            finally
            {
                isExecuting = false;
            }
        }
    }
}