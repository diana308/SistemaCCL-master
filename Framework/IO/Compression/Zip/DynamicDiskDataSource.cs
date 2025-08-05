namespace F.IO.ZipLib.Zip
{
    using System;
    using System.IO;

    public class DynamicDiskDataSource : IDynamicDataSource
    {
        public Stream GetSource(ZipEntry entry, string name)
        {
            Stream stream = null;
            if (name != null)
            {
                stream = File.OpenRead(name);
            }
            return stream;
        }
    }
}

