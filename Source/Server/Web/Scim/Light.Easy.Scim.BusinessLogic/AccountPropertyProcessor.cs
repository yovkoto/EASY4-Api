namespace Light.Easy.Scim.BusinessLogic
{
    using Light.Easy.Scim.Domain.Classes;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using Light.Easy.Scim.Domain.Enumerations;
    using System;

    public class AccountPropertyProcessor
    {
        public ScimAccountDto Dto { get; }

        public AccountPropertyProcessor(ScimAccountDto dto)
        {
            this.Dto = dto;
        }

        private void Add(PropertyValue pv)
        {
        }

        private void Remove(PropertyValue pv)
        {
        }

        private void Replace(PropertyValue pv)
        {
            var propSetter = new PropertySetter(this.Dto);
            propSetter.SetProperty(pv);
        }

        public bool Apply(AccountAlterationRequest alterationDto)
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
                    return true;

                default: throw new ArgumentException("Operation type not supported.");
            }

            return false;
        }
    }
}
