namespace Light.Easy.Web.Support.BusinessLogic.Services
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Support.Abstractions;
    using MassTransit;

    public class TmDataService : ITmDataService
    {
        private readonly IBookingService bookingService;
        private readonly IBus bus;

        public TmDataService(
            IBookingService bookingService,
            IBus bus)
        {
            this.bookingService = bookingService;
            this.bus = bus;
        }

        public async Task<OrderDTO> GetOrder(Guid id)
        {
            var order = await this.bookingService.GetOrderAsync(id);
            await this.AppendDocumentsSize(order);
            return order;
        }

        private async Task AppendDocumentsSize(OrderDTO order)
        {
            var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

            foreach (var document in order.Documents)
            {
                using var request = client.Create(new
                {
                    ContainerName = Constants.BlobContainerNames.Contracts,
                    BlobName = document.Name,
                });

                var response = await request.GetResponse<IBlobFileDownloadResponse>();
                var bytes = await response.Message.Data.Value;

                document.Metadata.FileSizeInBytes = Convert.ToInt32(bytes.Length * 0.9765625); // g.p. -> Converts 1KB = 1024 bytes
            }
        }
    }
}
