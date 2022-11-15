namespace Light.Easy.Cable.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OrderStateModel
    {
        public string vendorVpkn { get; set; }
        public string orderId { get; set; }
    }

    public class OrderStateResponseRaw : BaseModelContext<string>, IContainsError
    {
      public OrderStateBase orderstate { get; set; }
    }

    public class OrderStateBase
    {
        public int id { get; set; }
        /// <summary>
        /// OK -> The order was processed successfully.
        ///ACTIVE -> The order is still being processed.
        ///ERROR  -> An error occurred while processing the order.Please contact Vodafone Deutschland.
        ///IN_MANUAL_PROCESSING -> The order could not be processed automatically. Please get in contact with Vodafone Deutschland.
        /// </summary>
        public string status { get; set; }
        public string vpkn { get; set; }
        public string salesId { get; set; }
        public DateTime orderDate { get; set; }
        public string customerId { get; set; }
        public string customerFirstName { get; set; }
        public string customerLastName { get; set; }
        public string crm { get; set; }
        /// <summary>
        /// N/A ->Order is under review.
        /// Bereit für Selbstinstallation  Order processed; as soon as the customer has installed and connected, the order is active.
        ///  Bereit für Technikerinstallation  Order processed and contact details forwarded to sub-contractors for installation.
        ///  BuV ->	“Order is conditional”:  The order is still on hold because the technical or contractual requirements are not yet in place.
        ///  VVM-> “Pre-marketing”: Order is still in the queue because technical or contractual requirements are not yet in place.
        /// </summary>
        public string processingState { get; set; } // 
        public bool isActivated { get; set; }
        public string cancellationReason { get; set; }
        public string[] workorderIds { get; set; }
    }
}
