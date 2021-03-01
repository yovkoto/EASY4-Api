using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Abstractions
{
    public interface IStorage
    {
        /// <summary>
        /// Write file to the storage
        /// </summary>
        /// <param name="path">path to sotre the data incl. filename</param>
        /// <param name="data">base64 string</param>
        void Write(string path, string data);

        string Read(string path);
    }
}
