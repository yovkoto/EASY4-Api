namespace Light.Easy.Domain.Shared.Brand
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Error;
    using System;
    using System.Globalization;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public enum EEposRequestType
    {
        Undefined = 0,

        /// <summary>
        /// BNT - new customer
        /// </summary>
        PrintBnt = 1,
        ActivateBnt = 2,

        /// <summary>
        /// VVL - contract prolongation, TW - change tariff, for VF - the same.
        /// </summary>
        PrintVvl = 3,
        ActivateVvl = 4,
        PrintOption = 5,
        ActivateOption = 6,
        Login = 7,

        DslPrint = 50,
        DslActivate = 51,
        DslLogin = 57,
        DslAvailability = 58,

        VfPrint = 60,
        VfActivate = 61,

        /// <summary>
        /// Request login vf customer.
        /// </summary>
        VfLogin = 67,

        /// <summary>
        /// Request group information for a msisdn.
        /// </summary>
        VfGroupGet = 68,
    }

    public class EposContractCache : ICacheable
    {
        public const int OrderIdLength = 24;

        public const int OffsetOrderIndex = 23;

        public const int OffsetRequestType = 24;

        public const int OffsetVoid = 12;

        public const int OffsetEmployee = 20;

        private readonly string eposKey;

        public EposContractCache(string eposKey)
        {
            this.eposKey = eposKey;
        }

        public string Key
        {
            get { return $"epos:contract#{this.eposKey}"; }
        }

        public string EposKey
        {
            get
            {
                return this.eposKey;
            }
        }

        public DateTime Timestamp { get; set; }

        public string Username { get; set; }

        public int Index { get; set; }

        public EEposRequestType Type { get; set; }

        public int Counter { get; set; }

        /// <summary>
        /// Represents the epos client through we sent the first request.
        /// </summary>
        public int EposClientId { get; set; }

        public static EposContractCache Parse(string data)
        {
            EposContractCache c = new EposContractCache(data.Substring(0, EposContractCache.OrderIdLength));

            c.Timestamp = DateTime.ParseExact(data.Substring(0, 12), Defaults.EposOrderDateTime, CultureInfo.InvariantCulture);

            c.Username = $"{data.Substring(EposContractCache.OffsetVoid, 8)}-{data.Substring(EposContractCache.OffsetEmployee, 3)}";

            c.Index = Convert.ToInt32(data.Substring(EposContractCache.OffsetOrderIndex, 1), 16);

            if (data.Length >= EposContractCache.OffsetRequestType + 2)
            {
                c.Type = (EEposRequestType)Convert.ToInt32(data.Substring(EposContractCache.OffsetRequestType, 2));
            }

            return c;
        }

        public static bool TryParse(string data, out EposContractCache result)
        {
            result = null;

            try
            {
                result = EposContractCache.Parse(data);

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex.ToString());
            }

            return false;
        }

        /// <summary>
        /// Will translate this to epos unique request id.
        /// </summary>
        /// <param name="type">The type of the request <see cref="EEposRequestType"/>.</param>
        /// <returns>Will return ({12-761221123456}{11-99999999021}{1-i}{2-02}{3-XXX}).</returns>
        public string ToString(EEposRequestType type) => $"{this.Timestamp.ToString(Defaults.EposOrderDateTime)}" +
            $"{this.Username.Replace(Defaults.EposUsernameSeparator, string.Empty)}" +
            $"{this.Index.ToString("X")}" +
            $"{((int)type).ToString("D2")}" +
            $"{this.Counter.ToString("D3")}";
    }

    public class EposContractId
    {
        /// <summary>
        /// Will generate the unique contractid for the next request. Counter will be incremented.
        /// </summary>
        /// <param name="cache"><see cref="ICache"/> for caching functionality.</param>
        /// <param name="eposKey">Unique epos id for the order.</param>
        /// <param name="type">The type of the request <see cref="EEposRequestType"/>.</param>
        /// <param name="eposClientId">The id of the epos pod.</param>
        /// <returns><see cref="EposContractCache"/> as string.</returns>
        public static async Task<string> GetNext(
            ICache cache,
            string eposKey,
            EEposRequestType type,
            int eposClientId = 0)
        {
            var cacheable = new EposContractCache(eposKey);

            var item = await cache.GetObjectAsync<EposContractCache>(cacheable);

            if (item == null)
            {
                item = EposContractCache.Parse(eposKey);
            }
            else
            {
                item.Counter++;
            }

            // overwrite not allowed.
            if (item.EposClientId == 0)
            {
                item.EposClientId = eposClientId;
            }

            await cache.SetObjectAsync(item);

            return item.ToString(type);
        }

        public static async Task<EposContractCache> FetchAsync(ICache cache, string key)
            => await cache.GetObjectAsync<EposContractCache>(EposContractCache.Parse(key).EposKey);

        /// <summary>
        /// Generates unique order id. Max 16 per second.
        /// </summary>
        /// <param name="username">Current principal.</param>
        /// <param name="index">Some unique index.</param>
        /// <returns>Order ID in format: {12 = yyMMddHHmmss}{11 = username}{1 = index - HEX}.</returns>
        public static string GetOrderId(string username, int index = 0) => EposContractId.GetOrderId(DateTime.Now, username, index);

        /// <summary>
        /// Generates unique order id. Max 16 per second. This method should be called before iniital saving of a process/order.
        /// </summary>
        /// <param name="date">Date of order.</param>
        /// <param name="username">Current principal.</param>
        /// <param name="index">Some unique index.</param>
        /// <returns>Order ID in format: {12 = yyMMddHHmmss}{11 = username}{1 = index - HEX}.</returns>
        public static string GetOrderId(DateTime date, string username, int index = 0)
        {
            if (index > 15 || index < 0)
            {
                throw new EasyException(ErrorCodes.Booking.OrderIndexWrong);
            }

            return $"{date.ToString(Defaults.EposOrderDateTime)}{username.Replace("-", string.Empty)}{index.ToString("X")}";
        }

        public static EEposRequestType GetEposRequestTypeCase(string orderId) => EposContractCache.Parse(orderId).Type;
    }
}
