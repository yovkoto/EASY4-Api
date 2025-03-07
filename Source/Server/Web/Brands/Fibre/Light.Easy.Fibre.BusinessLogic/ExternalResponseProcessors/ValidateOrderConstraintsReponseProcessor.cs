namespace Light.Easy.Fibre.BusinessLogic.ExternalResponseProcessors
{
    using Light.Easy.Fibre.BusinessLogic.Translation;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses.ValidateOrderConstraints;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    public class ValidateOrderConstraintsReponseProcessor
    {
        private readonly ValidateOrderConstraintsReponseRaw responseRaw;
        private readonly ILogger logger;
        private readonly string externalAPIRawErrorText;

        public VOCResult VOCResult { get; private set; }
        public ValidateOrderConstraintsResponse Result { get; private set; }

        public ValidateOrderConstraintsReponseProcessor(ValidateOrderConstraintsReponseRaw responseRaw, ILogger logger)
        {
            this.responseRaw = responseRaw;
            this.logger = logger;

            externalAPIRawErrorText = responseRaw?.Error?.Message;

            Result = new ValidateOrderConstraintsResponse();
        }

        private void DeserializeVOCResult()
        {
            if (!string.IsNullOrWhiteSpace(externalAPIRawErrorText))
            {
                try
                {
                    VOCResult = JsonConvert.DeserializeObject<VOCResult>(externalAPIRawErrorText);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $"Error trying to deserialize JSON: \"{externalAPIRawErrorText}\" to {nameof(VOCResult)}.");
                }
            }
        }

        private void GenerateResponse()
        {
            var error = VOCResult?.Error;
            var errorDetails = error?.Details;

            var generalErrorMessage = error?.Text ?? string.Empty;

            if (errorDetails != null)
            {
                Result.ValidationMessages =
                                                errorDetails
                                                .Select(x => new OrderConstraintValidationMessage()
                                                {
                                                    Code = x.Code,
                                                    Location = x.Location,
                                                    Text = x.Text ?? generalErrorMessage,
                                                    UIText = Translator.TryTranslate(x.Text ?? generalErrorMessage)
                                                })
                                                .ToList();
            }
            else
            {
                Result.ValidationMessages = new List<OrderConstraintValidationMessage>()
                {
                    new OrderConstraintValidationMessage()
                    {
                        Text = generalErrorMessage,
                        UIText = Translator.TryTranslate(generalErrorMessage)
                    }
                };
            }

            Result.ExternalAPIRawErrorText = externalAPIRawErrorText;
        }

        public void Process()
        {
            DeserializeVOCResult();

            if (VOCResult != null)
            {
                GenerateResponse();
            }
        }
    }
}
