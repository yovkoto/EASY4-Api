namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IEposCacheService
    {
        Task<T> Load<T>(string taskId);

        Task Save();

        Task Save<T>(T item)
            where T : ICacheable;

        /// <summary>
        /// Will load the cached item given bey the taskId.
        /// </summary>
        /// <typeparam name="T"><see cref="T"/>.</typeparam>
        /// <param name="taskId">Order being processed.</param>
        /// <param name="apply">Modificator method.</param>
        /// <returns>Object of type <see cref="T"/> or not-found exception.</returns>
        Task<T> Auto<T>(string taskId, Action<T> apply);

        T Unwrap<T>();
    }
}
