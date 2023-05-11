namespace Light.Easy.Web.IO.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface ITemoService
    {
        Task<object> ImportUctDialer(string content);

        Task<object> Find(string customerId);
    }
}
