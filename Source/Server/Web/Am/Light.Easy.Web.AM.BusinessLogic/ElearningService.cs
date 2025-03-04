namespace Light.Easy.Web.AM.BusinessLogic
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.EntityFrameworkCore;
    using static Light.Easy.Domain.Common.Constants;
    using System;

    public class ElearningService : IElearningService
    {
        private readonly IELearningRepository mainRepository;
        private readonly ILogger<ElearningService> logger;


        public ElearningService(
            IELearningRepository userRepository,
            ILogger<ElearningService> logger
            )
        {
            this.mainRepository = userRepository;
            this.logger = logger;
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

        public async Task<ELearning> HandleActivationCode(string username, string activationCode)
        {
           var eLearningData = await this.GetByActivationCode(activationCode);

           if (eLearningData == null)
           {
               throw new EasyException(ErrorCodes.Container.Am.ElearningNotFound, "Elearning not found with activationCode");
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

            return eLearningData ?? throw new EasyException(ErrorCodes.Container.Am.UserNotFound);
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
