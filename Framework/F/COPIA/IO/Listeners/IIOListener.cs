using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace F.IO.Listeners
{
    interface IIOListener
    {
        object GetConfigurableObject();
        ListenerStatus GetStatus();
        ListenerTypes GetListenerType();
        void Initialize();
        bool Start();
        bool Stop();
        bool Terminate();
        event OnReadEventHandler OnRead;
        event OnWriteEventHandler OnWrite;
    }
}
