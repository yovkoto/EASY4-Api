using Light.Easy.Domain.Data.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Brand.Abstractions
{
    public interface IBrandApiService
    {
        IApiResponse<D> Run<T,D>(IApiRequest request) where T : IApiResponse<D>, new();
    }
}
