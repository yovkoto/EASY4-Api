using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.EposParser.Web")]

namespace Light.Easy.EposParser.BusinessLogic
{
    using System.IO;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using System.Xml.XPath;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Dsl.Domain.Dtos.Responses;
    using Light.Easy.Epos.Domain.Messaging;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    internal class ParserService : Abstractions.IParserService
    {
        private readonly IBus bus;
        private readonly ILogger<ParserService> logger;

        public ParserService(IBus bus, ILogger<ParserService> logger)
        {
            this.bus = bus;
            this.logger = logger;
        }

        public async Task Parse(IEposOutputMessage eposOutputMessage)
        {
            string orderId = eposOutputMessage.OrderId;
            this.logger.LogTrace($"Start parsing orderId: {orderId}");

            EEposRequestType requestType = EposContractId.GetEposRequestTypeCase(orderId);

            // XmlDocument doc = new XmlDocument();
            // using (var ms = new MemoryStream(await eposOutputMessage.Xml.Value))
            // {
            //    doc.Load(ms);
            //    XPathNavigator navigator = doc.CreateNavigator();
            if (requestType == EEposRequestType.DslLogin)
            {
                await this.ParseDslCustomerLogin(eposOutputMessage);
            }
            else if (requestType == EEposRequestType.Undefined)
            {
                throw new EasyException(ErrorCodes.Parser.EEposRequestTypeInvalid);
            }

            // }
        }

        private async Task ParseDslCustomerLogin(IEposOutputMessage eposOutputMessage)
        {
            var response = new LoginCustomerResponseDto();
            response.OrderId = eposOutputMessage.OrderId;
            using (var ms = new MemoryStream(await eposOutputMessage.Xml.Value))
            {
                XmlSerializer xmlSerializer = null;
                if (!eposOutputMessage.HasError)
                {
                    Dsl.Domain.Xml.CustomerLoginResponseEn responseObject = null;

                    try
                    {
                        xmlSerializer = new XmlSerializer(typeof(Dsl.Domain.Xml.CustomerLoginResponseEn));
                        responseObject = (Dsl.Domain.Xml.CustomerLoginResponseEn)xmlSerializer.Deserialize(ms);
                    }
                    catch
                    {
                        this.logger.LogError("Cannot deserialize epos response");
                        throw;
                    }

                    /*
                     if (navigator.SelectSingleNode("/responses/syncFixedNetGetCustomerData/responseStatus/customerDataFound") != null)
                    {
                        // TODO: describe all the needed fields.
                        response.Firstname = navigator.SelectSingleNode("/responses/syncFixedNetGetCustomerData/customerInformation/customerInformationData/customerAsIs/mainPrivateCustomer/individual/forename").Value;
                        response.Surname = navigator.SelectSingleNode("/responses/syncFixedNetGetCustomerData/customerInformation/customerInformationData/customerAsIs/mainPrivateCustomer/individual/name").Value;
                    }
                    else
                    {
                        var error = navigator.SelectSingleNode("/responses/syncFixedNetGetCustomerData/responseStatus/backendHint/hintText");
                        if (error != null)
                        {
                            response.Error = error?.Value ?? navigator.SelectSingleNode("/responses/syncFixedNetGetCustomerData/responseStatus/error/errorNumber").Value;
                            response.ErrorCode = ErrorCodes.Parser.DslCustomerNotFound;
                        }
                        else
                        {
                            error = navigator.SelectSingleNode("/responses/syncFixedNetGetCustomerData/responseStatus/validationError/atLeastOneOfTheFollowingErrorsMustBeCorrected/validation/number");
                            if (error != null)
                            {
                                response.Error = error.Value;
                                response.ErrorCode = ErrorCodes.Parser.DslCustomerNotFound;
                            }
                        }
                    }
                     */
                    if (responseObject.syncFixedNetGetCustomerData[0].responseStatus.customerDataFound != null)
                    {
                        response.Firstname = responseObject.syncFixedNetGetCustomerData[0].customerInformation.customerInformationData.customerAsIs.mainPrivateCustomer.individual.forename;
                        response.Surname = responseObject.syncFixedNetGetCustomerData[0].customerInformation.customerInformationData.customerAsIs.mainPrivateCustomer.individual.name;
                    }
                    else if (responseObject.syncFixedNetGetCustomerData[0].responseStatus.backendHint != null)
                    {
                        response.ErrorCode = ErrorCodes.Parser.DslCustomerLoginFailed;
                        response.Error = responseObject.syncFixedNetGetCustomerData[0].responseStatus.backendHint.hintText;
                    }
                    else if (responseObject.syncFixedNetGetCustomerData[0].responseStatus.error != null)
                    {
                        response.ErrorCode = ErrorCodes.Parser.DslCustomerLoginFailed;
                        response.Error = responseObject.syncFixedNetGetCustomerData[0].responseStatus.error.errorNumber;
                    }

                    await this.bus.Publish<LoginCustomerResponseDto>(response);
                }
                else
                {
                    xmlSerializer = new XmlSerializer(typeof(Dsl.Domain.Xml.CustomerLoginErrorEnglishDSL));
                    var responseObject = (Dsl.Domain.Xml.CustomerLoginErrorEnglishDSL)xmlSerializer.Deserialize(ms);
                    response.Error = responseObject.error.errorText;
                    response.ErrorCode = ErrorCodes.Parser.GeneralParserRequestError;
                    await this.bus.Publish<LoginCustomerResponseDto>(response);
                }
            }
        }
    }
}
