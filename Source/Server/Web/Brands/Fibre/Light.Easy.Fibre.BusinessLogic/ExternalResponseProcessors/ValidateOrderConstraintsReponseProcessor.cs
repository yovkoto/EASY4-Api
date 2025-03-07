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

        public VOCResult VOCResult { get; private set; }
        public ValidateOrderConstraintsResponse Result { get; private set; }

        public ValidateOrderConstraintsReponseProcessor(ValidateOrderConstraintsReponseRaw responseRaw, ILogger logger)
        {
            this.responseRaw = responseRaw;
            this.logger = logger;

            Result = new ValidateOrderConstraintsResponse();
        }

        private void DeserializeVOCResult()
        {
            var json = responseRaw?.Error?.Message;

            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    VOCResult = JsonConvert.DeserializeObject<VOCResult>(json);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $"Error trying to deserialize JSON: \"{json}\" to {nameof(VOCResult)}.");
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
