using System;
using System.Net;
using System.Net.Sockets;

namespace F.Net.ClientServer
{
    /// <summary>
    /// SynersysFramework networking protocol.
    /// All this server dous is recieving files no protocol is implemented
    /// yet.
    /// </summary>
    public class INPServer : ServerBase
    {
        public event EventHandler RecieveCompleted;

        public void OnRecieveCompleted()
        {
            if (RecieveCompleted != null)
                RecieveCompleted(this, new EventArgs());
        }

        public INPServer(string localIP, int port)
            : base(localIP, port)
        {

        }

        // all i have to do if override this function and redirect
        // the data to a file.
        public override void OnDataRecieved(ClientInfo info)
        {
            // check if the stream is empty
            if (info.Socket.Available == 0)
                OnRecieveCompleted();

            base.OnDataRecieved(info);
        }
    }

}
