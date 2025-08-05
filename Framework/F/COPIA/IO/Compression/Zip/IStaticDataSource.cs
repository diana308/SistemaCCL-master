namespace F.IO.ZipLib.Zip
{
    using System.IO;

    public interface IStaticDataSource
    {
        Stream GetSource();
    }
}

