namespace Light.Easy.Cron.BusinessLogic.Models
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class SaveUserToAMrequest : ApiRequest
    {
        public SaveUserToAMrequest(UserDTO model, string url, string token)
        {
            this.AuthRequired = false;
            this.Url = url;
            this.Method = System.Net.Http.HttpMethod.Post;
            this.noBrandRelatedRequest = true;
            this.Model = JsonConvert.SerializeObject(model);
            this.Operation = new Domain.Security.OperationContext();
            this.Headers = new Dictionary<string, string>();
            this.Headers.Add("Authorization", token);
        }
    }
}
