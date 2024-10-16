namespace Light.Easy.Web.AM.Api.Messaging
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Messaging.Consumers;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using MassTransit;

    public class GetSupportTypesAmConsumerDefinition : BaseConsumerDefinition<GetSupportTypesAmConsumer>
    {
        public GetSupportTypesAmConsumerDefinition()
            : base("get-support-types-am")
        {
        }
    }

    public class GetSupportTypesAmConsumer : IConsumer<GetTypesRequest>
    {
        private readonly IAccountService accountService;
        private readonly IUserService userService;
        private readonly IGroupService groupService;

        public GetSupportTypesAmConsumer(IAccountService accountService, IUserService userService, IGroupService groupService)
        {
            this.accountService = accountService;
            this.userService = userService;
            this.groupService = groupService;
        }

        public async Task Consume(ConsumeContext<GetTypesRequest> context)
        {
            // try
            //  {
            var resBokPackage = this.accountService.GetAccountBookingPackageTypes();
            var resFilter = this.accountService.GetAccountFilterTypes();
            var resRegion = this.accountService.GetAccountRegionTypes();
            var resSalutation = await this.userService.GetSalutations();
            var resPosType = await this.userService.GetPositions();
            var resUserStat = await this.userService.GetStatuses();
            var resUserType = await this.userService.GetUserTypes();
            var resRoles = await this.userService.GetRoles(ERoleRight.visible);
            var messageGroups = await this.groupService.GetGroupTypes();
            var users = MappingProfile.MapperInstance.Map<IEnumerable<UserDTO>, IEnumerable<UserSimpleDTO>>(await this.userService.GetByType((int)EUserType.vodafone));

            // }
            //  catch (Exception e)
            //  {
            //   throw new EasyException(ErrorCodes.Container.Epm.GetTypesFailed);
            // }
            await context.RespondAsync<IGetSupportTypesResponse>(new
            {
                context.Message.CorrelationId,
                ResponseTypeFromService = new GetTypesResponse
                {
                    AccountBookingPackageType = resBokPackage.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    AccountFilterType = resFilter.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    Regions = resRegion.Select(x => new Easy.Domain.Shared.Models.ListBase<string>() { Id = x.Id, Name = x.Name }),
                    Salutations = resSalutation.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    Positions = resPosType.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    Statuses = resUserStat.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    UserTypes = resUserType.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name }),
                    Roles = resRoles.Select(x => new Easy.Domain.Shared.Models.ListBaseDescFlag<string>() { Id = x.Name, Name = x.Description, Description = x.Description, Flag = x.Flag }),
                    Users = users,
                    MessageGroups = messageGroups.Select(x => new Easy.Domain.Shared.Models.ListBase<int>() { Id = x.Id, Name = x.Name, IsSelectable = x.IsSelectable })
                }
            });
        }
    }
}
