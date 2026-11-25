using System;
using System.Collections.Generic;
using System.Text;

namespace E.Project.Funktionsdelegaten
{
    public class MyEventClass
    {
        public event EventHandler MyEvent;

        public void ReiseEvent()
        {
            MyEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
