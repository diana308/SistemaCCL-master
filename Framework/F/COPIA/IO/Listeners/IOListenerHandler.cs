using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using F.Runtime.Application.Services;

namespace F.IO.Listeners
{
    public class InstanceCollection : Dictionary<string, object>
    {
    }
    /// <summary>
    /// 
    /// </summary>
    public class IOListenerHandler
    {
        public event OnReadEventHandler OnRead;
        public event OnWriteEventHandler OnWrite;

        private InstanceCollection instances;

        public InstanceCollection Instances
        {
            get
            {
                if (instances == null) instances = new InstanceCollection();
                return instances;
            }
            set { instances = value; }
        }
        private AddInHandler listeners;

        public AddInHandler Listeners
        {
            get
            {
                if (listeners == null)
                {
                    listeners = new AddInHandler();
                }
                return listeners;

            }
            set { listeners = value; }
        }
        /// <summary></summary>
        private string listenersPath;
        /// <summary>
        /// 
        /// </summary>
        public string ListenersPath
        {
            get { return listenersPath; }
            set
            {
                listenersPath = value;
                Listeners.SearchPath = value;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public IOListenerHandler(string path)
        {
            Listeners.Pattern = "*.dll";
            Listeners.Implements = "F.IO.Listeners.IIOListener";
            Listeners.SearchPath = path;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Start(string name)
        {
            bool toRet = false;

            if (Listeners.AddIns.ContainsKey(name))
            {
                if (Instances.ContainsKey(name))
                {
                    ((IIOListener)Instances[name]).Start();
                }
                else
                {
                    Instances.Add(name, LoadListener(name));
                }
                toRet = true;
            }

            return toRet;

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Stop(string name)
        {
            bool toRet = false;
            if (Listeners.AddIns.ContainsKey(name))
            {
                if (Instances.ContainsKey(name))
                {
                    ((IIOListener)Instances[name]).Stop();
                }
            }

            return toRet;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool StartAll()
        {
            bool toRet = false;


            return toRet;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool StopAll()
        {
            bool toRet = false;


            return toRet;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public bool Install(string path)
        {
            bool toRet = false;

            Listeners.Install(path);

            return toRet;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Uninstall(string name)
        {
            bool toRet = false;
            Listeners.Uninstall(name);

            return toRet;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ArrayList GetList()
        {
            ArrayList toRet = new ArrayList();

            if (Listeners.AddIns.Count > 0)
            {
                foreach (KeyValuePair<string, AddIn> it in Listeners.AddIns)
                {
                    toRet.Add(it.Key);
                }
            }

            return toRet;
        }
        /// <summary>
        /// 
        /// </summary>
        public void UninstallAll()
        {
            if (Listeners.AddIns.Count > 0)
            {
                foreach (KeyValuePair<string, AddIn> it in Listeners.AddIns)
                {
                    if (System.IO.File.Exists(it.Value.AssemblyPath))
                    {
                        System.IO.File.Delete(it.Value.AssemblyPath);
                    }
                }
                Listeners.AddIns.Clear();
            }


        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public object LoadListener(string name)
        {
            object toRet = null;
            if (Listeners.AddIns.ContainsKey(name))
            {
                toRet = Listeners.GetInstance(name);
                ((IIOListener)toRet).OnRead += new OnReadEventHandler(IOListenersHandler_OnRead);
                ((IIOListener)toRet).OnWrite += new OnWriteEventHandler(IOListenersHandler_OnWrite);
            }
            return toRet;
        }

        void IOListenersHandler_OnWrite(object sender, streamEventArgs e)
        {
            OnWrite(sender, e);
        }

        void IOListenersHandler_OnRead(object sender, streamEventArgs e)
        {
            OnRead(sender, e);
        }
    }
}
