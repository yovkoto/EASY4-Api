namespace Light.Easy.Cron.BusinessLogic.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Utils;

    public class GetAllUsersAMResponse : Base, IApiResponse<List<UserDTO>>
    {
        public List<UserDTO> Data { get; set; }

        public ApiError Error { get; set; }

        public bool Ok { get; set; }

        public NetResult Result { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public string GetHeaders()
        {
            if (this.Headers == null)
            {
                return null;
            }

            return string.Join(Defaults.DefaultListSeparator, this.Headers.Select(x => $"{x.Key}={x.Value}").ToList());
        }
    }
}
