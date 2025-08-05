using System;
using System.Collections.Generic;
using System.Text;

namespace F.IO.Listeners {
    public enum ListenerTypes
    {
        USB,
        Serial,
        File,
        Socket
    }
    public enum ListenerStatus
    {
        Listening,
        Feching,
        Reading,
        Writing,
        Disabled,
        Initializing,
        Broken,
        Error,
        IDLE
    }


    public class streamEventArgs : EventArgs
    {
        private string name;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        private ListenerTypes listenerType;

        public ListenerTypes ListenerType
        {
            get { return listenerType; }
            set { listenerType = value; }
        }
        private byte[] stream;
        public byte[] Stream
        {
            get
            {
                return stream;
            }
            set
            {
                stream = value;
            }
        }
        public override string ToString()
        {
            return stream.ToString();
        }
        public string ToString(Encoding enc)
        {
            return enc.GetString(stream);
        }
    }

    public delegate void OnReadEventHandler(System.Object sender, streamEventArgs e);
    public delegate void OnWriteEventHandler(System.Object sender, streamEventArgs e);
}