namespace file.Task2
{
    public class WhatEvent
    {
        public delegate void EventHandler(string message);
        public event EventHandler OnEvent;

        public void TriggerEvent(string message)
        {
            OnEvent?.Invoke(message);
        }

    }
}
