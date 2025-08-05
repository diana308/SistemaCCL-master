using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.IO.Compression;


namespace F.IO.Compression.Zip.Compression
{
    class ExtractZIP
    {
        public static void Decompress(FileInfo fi)
        {
            // Get the stream of the source file.
            using (FileStream inFile = fi.OpenRead())
            {
                // Get original file extension, for example
                // "doc" from report.doc.gz.
                string curFile = fi.FullName;
                string origName = curFile.Remove(curFile.Length -
                        fi.Extension.Length);

                //Create the decompressed file.
                using (FileStream outFile = File.Create(origName))
                {
                    using (GZipStream Decompress = new GZipStream(inFile,
                            CompressionMode.Decompress))
                    {
                        // Copy the decompression stream 
                        // into the output file.
                        Decompress.CopyTo (outFile);

                        Console.WriteLine("Decompressed: {0}", fi.Name);
                        

                    }
                }
            }
        }


        public FileStream Decompress(FileInfo fi, FileStream outFile)
        {
            // Get the stream of the source file.
            using (FileStream inFile = fi.OpenRead())
            {
                // Get original file extension, for example
                // "doc" from report.doc.gz.
                string curFile = fi.FullName;
                string origName = curFile.Remove(curFile.Length -
                        fi.Extension.Length);

                //Create the decompressed file.
                using (outFile = File.Create(origName))
                {
                    using (GZipStream Decompress = new GZipStream(inFile,
                            CompressionMode.Decompress))
                    {
                        // Copy the decompression stream 
                        // into the output file.
                        Decompress.CopyTo(outFile);

                        return outFile;
                    }
                }
            }
        }


        /*
        public void DescomprimirArchivo(string ficheroComprimido, string rutaDestino)
        {
            using (FileStream archivoSalida = File.Create(rutaDestino))
            {
                using (FileStream ficheroEntrada = File.OpenRead(ficheroComprimido))
                {
                    using (GZipStream zip = new GZipStream(ficheroEntrada, CompressionMode.Decompress))
                    {
                        zip.CopyTo(archivoSalida);
                    }
                }
            }
        }

        */

    }
}
