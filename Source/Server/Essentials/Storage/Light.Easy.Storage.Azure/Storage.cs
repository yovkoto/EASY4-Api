using System;
using Light.Easy.Domain.Abstractions;

namespace Light.Easy.Storage.Azure
{
    public class Storage : IStorage
    {
        public string Read(string path)
        {
            throw new NotImplementedException();
        }

        public void Write(string path, string data)
        {
            throw new NotImplementedException();
        }
    }
}
