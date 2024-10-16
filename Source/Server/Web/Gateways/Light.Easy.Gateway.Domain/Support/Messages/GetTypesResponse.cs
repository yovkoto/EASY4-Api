namespace Light.Easy.Gateway.Domain.Support.Messages
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data.DTO.Base;

    public class GetTypesResponse : BaseModelContext<string>, IContainsError
    {
        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> AccountBookingPackageType { get; set; } // from AM service

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> AccountFilterType { get; set; } // from AM service

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<string>> Regions { get; set; } // from AM service

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> MessageGroups { get; set; } // from AM service

        // not for now
        // public IEnumerable<Easy.Domain.Shared.Models.ListBase<string>> AccountStatusType { get; set; } // from AM service
        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> ActivationType { get; set; } // from bookingservice

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> BusinessCase { get; set; } // from bookingservice

        // public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> CsType { get; set; } //not for now
        //  public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> OrderStatusType { get; set; }
        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> PortationType { get; set; } // from bookingservice

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> Salutations { get; set; } // from user service

        // public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> TanType { get; set; }
        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> Positions { get; set; } // from user service

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> Statuses { get; set; } // from user service

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> UserTypes { get; set; } // from user service

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> PropertyType { get; set; } // from epm service

        public IEnumerable<Easy.Domain.Shared.Models.ListBaseDescFlag<string>> Roles { get; set; } // from AM service

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> MonitoringStatusType { get; set; } // from log service

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> MonitoringType { get; set; } // from log service

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> JournalType { get; set; } // from log service

        public IEnumerable<Easy.Domain.Shared.Models.ListBase<int>> Groups { get; set; } // from AM service

        public IEnumerable<UserSimpleDTO> Users { get; set; } // from AM service
    }

    public interface IGetSupportTypesResponse
    {
        public int Index { get; set; }

        public Guid CorrelationId { get; set; }

        public GetTypesResponse ResponseTypeFromService { get; set; }
    }
}
