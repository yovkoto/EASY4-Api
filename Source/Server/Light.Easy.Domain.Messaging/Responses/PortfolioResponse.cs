namespace Light.Easy.Domain.Messaging.Responses
{
    using System;
    using System.Linq;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Shared.Models.Base;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;

    // todo: (2024-01-22) sm: need refactoring EPM models should be global.
    public class PortfolioResponse : CollectableResponse<PortfolioBrand>, IHasError
    {
        public Guid CorrelationId { get; set; }

        public ApiError Error { get; set; }
    }

    /// <summary>
    /// The main object wich contain the information nedded in UI to manage/book a brand tarifs etc.
    /// </summary>
    public class PortfolioBrand : BaseModelWithError<string>, IBusCorrelation, IHasRequestStatus
    {
        public PortfolioBrand() { }

        public PortfolioBrand(string id)
        {
            this.Id = id;
        }

        public Guid CorrelationId { get; set; }

        public ERequestStatus Status { get; set; }

        public BrandEPM Data { get; set; }

        //public MessageData<string> Raw { get; set; }
        public string Raw { get; set; }

        // todo: (2024-01-24) sm: merge with Availability - never multiply code :)
        public PortfolioBrand AutoStatus()
        {
            if (this.Status == ERequestStatus.Running || this.Status == ERequestStatus.Undefined)
            {
                if (this.Error != null)
                {
                    this.Status = ERequestStatus.Failed;
                }
                else if (this.Raw != null)
                {
                    this.Status = ERequestStatus.Done;
                }
            }

            return this;
        }
    }
}