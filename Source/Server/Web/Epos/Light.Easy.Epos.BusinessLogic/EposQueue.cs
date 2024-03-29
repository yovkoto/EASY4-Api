namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Domain.Shared.Models.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface ICacheQueue<T>
    {
        Task Save<T>();

        Task Delete(string key);

        /// <summary>
        /// will export the current queue to storage. e.g. azure. PAth shoud include for example the epos-id of current MS.
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        Task Copy(IEnumerable<T> items);

        /// <summary>
        /// Will import a set of items to the current queue. Needed to have an option to manually push some data into the queue.
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        Task Import(IEnumerable<T> items);
    }

    /// <summary>
    /// currentlu the filename will be the id of ths object.
    /// </summary>
    public class EposQueueFile : BaseModel<string>
    {
    }

    public class EposQueue : ICacheQueue<EposQueueFile>
    {
        public EposQueue(EposContext context)
        { 
        
        }

        public async Task Copy(IEnumerable<EposQueueFile> items)
        {
            throw new NotImplementedException();
        }

        public async Task Delete(string key)
        {
            throw new NotImplementedException();
        }

        public async Task Import(IEnumerable<EposQueueFile> items)
        {
            throw new NotImplementedException();
        }

        public async Task Save<T>()
        {
            throw new NotImplementedException();
        }
    }
}
