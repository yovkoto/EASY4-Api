namespace Light.Easy.Domain.Common.Utils
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    public static class StreamExtensions
    {
        public static byte[] ToByteArray(this Stream stream) {
            using (var memoryStream = new MemoryStream())
            {
                stream.CopyTo(memoryStream);

                return memoryStream.ToArray();
            }
        }
    }
}
