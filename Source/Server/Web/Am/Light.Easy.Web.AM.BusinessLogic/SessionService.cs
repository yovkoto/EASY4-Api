namespace Light.Easy.Web.AM.BusinessLogic
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils.Password;
    using Light.Easy.Domain.Common.Utils.Password.Policy;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class SessionService : ISessionService
    {
        private readonly ISessionRepository mainRepository;

        public SessionService(ISessionRepository userRepository)
        {
            this.mainRepository = userRepository;
        }

        public async Task<SessionDTO> Add(SessionDTO model)
        {
            var entity = MappingProfile.MapperInstance.Map<Session>(model);
            var user = await this.mainRepository.Add(entity);
            return model;
        }

        public async Task<IEnumerable<SessionDTO>> AddRange(IEnumerable<SessionDTO> models)
        {
            var entities = MappingProfile.MapperInstance.Map<IEnumerable<SessionDTO>, IEnumerable<Session>>(models);
            var users = await this.mainRepository.AddRange(entities);
            return models;
        }

        public async void Clear() => await this.mainRepository.Clear();

        public async Task<SessionDTO> Complete(Guid id)
        {
            var s = await this.GetByKeyAsSession(id);

            s.LoginCompleted = DateTime.Now;

            await this.Update(s);

            return MappingProfile.MapperInstance.Map<Session, SessionDTO>(s);
        }

        public async Task<SessionDTO> Finish(Guid id)
        {
            var s = await this.GetByKeyAsSession(id);

            s.LogoutDate = DateTime.Now;

            await this.Update(s);

            return MappingProfile.MapperInstance.Map<Session, SessionDTO>(s);
        }

        public async Task<bool> Exists(Guid id) =>
            await this.mainRepository.Query().AsNoTracking().AnyAsync(x => x.Id == id);

        public async Task<IEnumerable<SessionDTO>> Get()
        {
            var entities = await this.mainRepository.Get();
            return MappingProfile.MapperInstance.Map<IEnumerable<Session>, IEnumerable<SessionDTO>>(entities);
        }

        public async Task<SessionDTO> GetByKey(params object[] keyValues)
        {
            var session = await this.GetByKeyAsSession(keyValues);
            return MappingProfile.MapperInstance.Map<SessionDTO>(session);
        }

        public async Task<Session> GetByKeyAsSession(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Container.Am.SessionKeyMissing);
            }

            var keys = keyValues
                .Where(x => x != null)
                .Select(x => Guid.Parse(x.ToString()))
                .ToList();

            var session = await this.mainRepository.Query()
                .FirstOrDefaultAsync(u => keys.Contains(u.Id));

            if (session == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.SessionNotFound);
            }

            return session;
        }

        public async Task Remove(SessionDTO model)
        {
            var entity = MappingProfile.MapperInstance.Map<Session>(model);
            await this.mainRepository.Remove(entity);
        }

        public async Task RemoveByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Container.Am.SessionKeyMissing);
            }

            var user = await this.mainRepository.GetByKey(keyValues);

            if (user == null)
            {
                throw new EasyException(ErrorCodes.Container.Am.SessionNotFound);
            }

            await this.mainRepository.Remove(user);
        }

        public async Task<SessionDTO> Start(SessionDTO model, Action<Session> apply)
        {
            var entity = new Session()
            {
                UserId = model.UserId,
                Initiated = DateTime.Now
            };

            apply?.Invoke(entity);

            await this.mainRepository.Add(entity);

            return MappingProfile.MapperInstance.Map<SessionDTO>(entity);
        }

        public async Task Update(SessionDTO model)
        {
            if (!await this.Exists(model.Id))
            {
                throw new ArgumentNullException("Session does not exist!");
            }

            var entity = MappingProfile.MapperInstance.Map<Session>(model);
            await this.mainRepository.Update(entity);
        }

        public async Task Update(Session session)
        {
            if (!await this.Exists(session.Id))
            {
                throw new ArgumentNullException("Session does not exist!");
            }
            await this.mainRepository.Update(session);
        }
    }
}
