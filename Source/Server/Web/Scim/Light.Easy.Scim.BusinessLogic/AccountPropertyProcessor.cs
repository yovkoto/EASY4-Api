namespace Light.Easy.Scim.BusinessLogic
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Scim.Domain.Classes;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using Light.Easy.Scim.Domain.DTO;
    using Light.Easy.Scim.Domain.Enumerations;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json.Linq;
    using System;

    public class AccountPropertyProcessor
    {
        private JObject jObject;
        private readonly ILogger logger;

        public AccountPropertyProcessor(AccountTableDto dto, ILogger logger)
        {
            this.jObject = JObject.FromObject(dto);
            this.logger = logger;
        }

        private void Add(PropertyValue property)
        {
        }

        private void Remove(PropertyValue property)
        {
        }

        private void Replace(PropertyValue property)
        {
        }

        public void Apply(AccountAlterationDto alterationDto)
        {

            var pv = PropertyValue.FromDto(alterationDto);

            switch (alterationDto.AlterationType)
            {
                case AlterationTypes.Add:
                    this.Add(pv);
                    break;
                case AlterationTypes.Remove:
                    this.Remove(pv);
                    break;
                case AlterationTypes.Replace:
                    this.Replace(pv);
                    break;

                default: throw new ArgumentException("Operation type not supported.");
            }
        }
    }
}
