namespace Light.Easy.Scim.BusinessLogic
{
    using Light.Easy.Scim.BusinessLogic.Abstractions;
    using Light.Easy.Scim.Domain.Classes;
    using Light.Easy.Scim.Domain.Classes.DTO.Own;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using Light.Easy.Scim.Domain.Enumerations;
    using System;
    using System.Threading.Tasks;

    public class AccountPropertyProcessor
    {
        private static string validGroupsOperationName = nameof(ScimAccountWithGroupsDto.Groups).ToLower();

        private readonly IAccountService accountService;

        public ScimAccountDto Dto { get; }

        public AccountPropertyProcessor(IAccountService accountService, ScimAccountDto dto)
        {
            this.accountService = accountService;
            this.Dto = dto;
        }

        private void ValidateAddRemoveProperty(PropertyValue pv)
        {
            if (pv.Name.ToLower() != validGroupsOperationName)
            {
                throw new NotImplementedException($"Only /{validGroupsOperationName} is supported.");
            }
        }

        //TODO: Extend this in case there are other list properties besides the groups.
        private async Task AddAsync(PropertyValue pv)
        {
            ValidateAddRemoveProperty(pv);

            await accountService.GrantAccessRight(this.Dto.U_ID, pv.Value);
        }

        //TODO: Extend this in case there are other list properties besides the groups.
        private async Task RemoveAsync(PropertyValue pv)
        {
            ValidateAddRemoveProperty(pv);

            await accountService.RevokeAccessRight(this.Dto.U_ID, pv.Value);
        }

        private void Replace(PropertyValue pv)
        {
            var propSetter = new PropertySetter(this.Dto);

            propSetter.SetProperty(pv);
        }

        public async Task<bool> ApplyAsync(AccountAlterationRequest alterationDto)
        {
            var pv = PropertyValue.FromDto(alterationDto);

            switch (alterationDto.AlterationType)
            {
                case AlterationTypes.Add:
                    await this.AddAsync(pv);
                    break;

                case AlterationTypes.Remove:
                    await this.RemoveAsync(pv);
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
