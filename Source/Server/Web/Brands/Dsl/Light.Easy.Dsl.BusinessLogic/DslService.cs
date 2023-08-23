using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.Dsl.Web")]

namespace Light.Easy.Dsl.BusinessLogic
{
    using System;
    using System.IO;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using Light.Easy.Dsl.Domain.Dtos.Requests;
    using Light.Easy.Dsl.Domain.Dtos.Responses;
    using Light.Easy.Dsl.Domain.Xml.Requests;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;

    internal class DslService : Abstractions.IDslService
    {
        private readonly IBus bus;

        public DslService(IBus bus)
        {
            this.bus = bus;
        }

        public static LoginCustomerXmlRequest ToModel(LoginCustomerRequestDto dto)
        {
            return new LoginCustomerXmlRequest()
            {
                BirthDate = dto.BirthDate,
                AreaCode = dto.AreaCode,
                LocalNumber = dto.LocalNumber,
                OrderId = dto.OrderId,
                Void = dto.Void
            };
        }

        public async Task<LoginCustomerResponseDto> LoginCustomer(LoginCustomerRequestDto request)
        {
            LoginCustomerXmlRequest req = ToModel(request);

            XmlSerializer serializer = new XmlSerializer(typeof(LoginCustomerXmlRequest));
            using (var ms = new MemoryStream())
            {
                using (XmlWriter writer = XmlWriter.Create(ms))
                {
                    serializer.Serialize(writer, req);
                    await this.bus.Publish<IInitialEposRequestMessage>(new
                    {
                        FileName = req.OrderId,
                        Requestor = "TODO", // TODO: the ip of the requestor
                        Xml = ms,
                        InputCreated = DateTime.Now,
                    });
                }
            }

            throw new NotImplementedException(); // TODO:
        }

       
    }
}
