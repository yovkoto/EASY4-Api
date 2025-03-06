namespace Light.Easy.Web.AM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    public class ElearningService : IElearningService
    {
        private readonly IELearningRepository mainRepository;
        private readonly ILogger<ElearningService> logger;
        private readonly IUserService userService;


        public ElearningService(
            IELearningRepository userRepository,
            ILogger<ElearningService> logger,
            IUserService userService)
        {
            this.mainRepository = userRepository;
            this.logger = logger;
            this.userService = userService;
        }

        public async Task<ELearning> Add(ELearning entity)
        {
            throw new System.NotImplementedException();
        }

        public Task<IEnumerable<ELearning>> AddRange(IEnumerable<ELearning> entities)
        {
            throw new System.NotImplementedException();
        }

        public void Clear()
        {
            throw new System.NotImplementedException();
        }

        public Task<IEnumerable<ELearning>> Get()
        {
            throw new System.NotImplementedException();
        }

        public Task<ELearning> GetByKey(params object[] keyValues)
        {
            throw new System.NotImplementedException();
        }

        public async Task<ELearning> HandleActivationCode(User user,string username, string activationCode)
        {
           var eLearningData = await this.GetByActivationCode(activationCode);

           if (eLearningData == null)
            {
                await this.userService.SetPenalties(user);

                throw EasyException.WithSupport(ErrorCodes.Container.Am.ElearningNotFound, user.GetPenalty());
           }

           // If Used == 1, throw an exception
           if (eLearningData.Used == 1)
           {
                throw new EasyException(ErrorCodes.Container.Am.ActivationCodeHasConflicted, "ActivationCode has been used");
           }

            // If Used == 0, update the record
           eLearningData.Used = 1;
           eLearningData.Username = username;
           eLearningData.Timestamp = DateTime.UtcNow;

           await this.mainRepository.Update(eLearningData);

           return eLearningData;
        }

        public async Task<ELearning> GetByActivationCode(string activationCode)
        {
            var eLearningData = await this.mainRepository.Query()
            .FirstOrDefaultAsync(x => x.ActivationCode == activationCode);

            return eLearningData;
        }

        public Task Remove(ELearning entity)
        {
            throw new System.NotImplementedException();
        }

        public Task RemoveByKey(params object[] keyValues)
        {
            throw new System.NotImplementedException();
        }

        public Task Update(ELearning entity)
        {
            throw new System.NotImplementedException();
        }
    }
}
