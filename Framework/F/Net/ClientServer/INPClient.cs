using System;
using System.Net;
using System.Net.Sockets;
using System.IO;

namespace F.Net.ClientServer
{
    /// <summary>
    /// Summary description for INPClient.
    /// </summary>
    public class INPClient : ClientBase
    {
        public INPClient(string serverIP, int port)
            : base(serverIP, port)
        {
        }

        public void SendFile(string fileName)
        {
            FileStream fs = new FileStream(
                fileName, FileMode.Open);

            byte[] im = new byte[fs.Length];

            fs.Read(im, 0, im.Length);

            base.Send(im);
        }
    }

}
