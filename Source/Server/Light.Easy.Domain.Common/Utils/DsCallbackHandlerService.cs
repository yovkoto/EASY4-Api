namespace Light.Easy.Domain.Common.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Error;

    public static class DsCallbackHandlerService
    {
        private static Dictionary<Guid, string> callbackUrls = [];
        private static Dictionary<Guid, string> callbackRequests = [];

        public static void AddCallbackRequestData(Guid orderId, string callbackRequestData, string callbackUrl)
        {
            callbackRequests[orderId] = callbackRequestData;
            callbackUrls[orderId] = callbackUrl;
        }

        public static string GetCallbackRequestData(Guid orderId)
        {
            if (!callbackRequests.ContainsKey(orderId))
            {
                return string.Empty;
            }

            return callbackRequests[orderId];
        }

        public static void RemoveCallbackRequestData(Guid orderId)
        {
            callbackRequests.Remove(orderId);
            callbackUrls.Remove(orderId);
        }

        public static void ClearCallbacks()
        {
            callbackUrls.Clear();
            callbackRequests.Clear();
        }

        public static async Task<HttpResponseMessage> ExecuteRequest(Guid orderId)
        {
            using var client = new HttpClient();

            if (!callbackRequests.ContainsKey(orderId))
            {
                return null;
            }

            var data = callbackRequests[orderId];

            if (data is null)
            {
                throw new EasyException(Constants.ErrorCodes.Container.Ds.CallbackDataNotAvailable);
            }

            var content = new StringContent(data, Encoding.UTF8, "application/json");

            if (!callbackUrls.ContainsKey(orderId))
            {
                return null;
            }

            var callbackUrl = callbackUrls[orderId];

            if (callbackUrl is null)
            {
                throw new EasyException(Constants.ErrorCodes.Container.Ds.CallbackUrlNotResitered);
            }

            return await client.PostAsync(callbackUrl, content);
        }

        public static async Task<NetResult> Deliver(IBrandApiService api, DsCallbackModel model)
        {

        }
    }

    public class DsCallbackModel
    {
        public string Pdf { get; set; }

        public Guid OrderId { get; set; }

        public string CallbackUrl { get; set; }

        public bool SecurityCheckFailed { get; set; }
    }
}
