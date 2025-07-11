namespace Light.Easy.Web.Support.BusinessLogic.Services
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Support.Abstractions;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    public class TmDataService : ITmDataService
    {
        private readonly IBookingService bookingService;
        private readonly IBus bus;
        private readonly ILogger<TmDataService> logger;

        public TmDataService(
            IBookingService bookingService,
            IBus bus,
            ILogger<TmDataService> logger)
        {
            this.bookingService = bookingService;
            this.bus = bus;
            this.logger = logger;
        }

        public async Task<OrderDTO> GetOrder(Guid id)
        {
            var order = await bookingService.GetOrderAsync(id);
            await AppendDocumentsSize(order);
            return order;
        }

        private async Task AppendDocumentsSize(OrderDTO order)
        {
            if (order?.Documents == null || !order.Documents.Any())
            {
                this.logger.LogWarning("No documents found in order {OrderId}", order?.Id);
                return;
            }

            var client = bus.CreateRequestClient<IBlobFileDownloadRequest>();

            foreach (var document in order.Documents)
            {
                try
                {
                    this.logger.LogInformation("Processing document: {DocumentName}", document?.Name);

                    using var request = client.Create(new
                    {
                        ContainerName = Constants.BlobContainerNames.Contracts,
                        BlobName = document?.Name,
                    });

                    var response = await request.GetResponse<IBlobFileDownloadResponse>();
                    var bytes = await response.Message.Data.Value;

                    document.Metadata.FileSizeInBytes = Convert.ToInt32(bytes.Length * 0.9765625);
                    this.logger.LogInformation("File size updated for {DocumentName}: {Size} bytes", document?.Name, document.Metadata.FileSizeInBytes);
                }
                catch (Exception ex)
                {
                    this.logger.LogError(ex, "Failed to append file size for document {DocumentName}", document?.Name);
                }
            }
        }

    }
}
