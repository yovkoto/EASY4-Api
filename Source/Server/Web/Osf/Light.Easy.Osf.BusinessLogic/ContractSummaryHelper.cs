using Light.Easy.Models.DTO.Booking;
using Light.Easy.Osf.Domain.DocumentModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Osf.BusinessLogic
{
    public class ContractSummaryHelper
    {
        public cs Prepare(ProcessDTO process)
        {
            var cs = new cs()
            {
                ContractSummaryId = process.Id.ToString()
            };

            return cs;
        }
    }

    public class ContractSummaryResult
    {
        public cs cs { get; set; }

        public List<string> DebugInformation { get; set; } = new List<string>();
    }
}
