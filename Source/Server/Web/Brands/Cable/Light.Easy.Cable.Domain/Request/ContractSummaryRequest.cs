namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Cable.Domain.Model;
    using static Light.Easy.Cable.Domain.Model.OrderBase;

    public class ContractSummaryRequest : CableBaseRequest
    {
        public ContractSummaryRequest(OperationContext context)
        {
            var order = context.Model as OrderDTO;
            this.Model = this.FromDTO(order);
            this.Operation = context;
            this.Method = System.Net.Http.HttpMethod.Post;
            this.Url = $"/contractsummary";
        }

        Order FromDTO(OrderDTO input)
        {
            Order tmp = input.SupportData as Order;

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
