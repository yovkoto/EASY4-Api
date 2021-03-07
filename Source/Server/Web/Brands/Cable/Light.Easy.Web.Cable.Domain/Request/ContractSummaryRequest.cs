namespace Light.Easy.Web.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Cable.Domain.Model;
    using System;
    using System.Collections.Generic;
    using System.Text;


    public class ContractSummaryRequest : CableBaseRequest
    {
        public ContractSummaryRequest(OperationContext context)
        {
            var order = context.model as OrderDTO;
            this.model = this.FromDTO(order);
            this.operation = context;
            this.method = System.Net.Http.HttpMethod.Post;
            this.url = $"/contractsummary";
        }

        Order FromDTO(OrderDTO input) {
            Order tmp = input.supportData as Order;

            return tmp;
            //Order o = new Order()
            //{
            //    cable = new OrderCable() { 
            //        @private = new PrivateOrder() { 
            //            selection = tmp.cable.@private.selection
            //        }
            //    }
            //};
        }
    }
}
