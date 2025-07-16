namespace Light.Easy.Domain.Shared.Zip
{
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public static class ZipUtility
    {
        public static byte[] CreateZipFromBase64Pdfs(List<Document> docs)
        {
            using (var zipStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
                {
                    for (int i = 0; i < docs.Count; i++)
                    {
                        var base64 = docs[i].Content;

                        // Decode base64 to PDF byte array
                        byte[] pdfBytes;
                        try
                        {
                            pdfBytes = Convert.FromBase64String(base64);
                        }
                        catch (FormatException ex)
                        {
                            throw new InvalidOperationException($"Item at index {i} is not valid base64.", ex);
                        }

                        // Name files as file1.pdf, file2.pdf, etc.
                        var entryName = docs[i].Name;

                        var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);

                        using (var entryStream = entry.Open())
                        {
                            entryStream.Write(pdfBytes, 0, pdfBytes.Length);
                        }
                    }
                }

                // Reset the stream position and return byte array
                zipStream.Position = 0;
                return zipStream.ToArray();
            }
        }
    }
}
