namespace Light.Easy.Web.AM.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain.Models;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;

    public class UserService : IUserService
    {
        private readonly IUserRepository mainRepository;

        public UserService(IUserRepository userRepository)
        {
            this.mainRepository = userRepository;
        }

        public async Task<User> Add(User entity) => await this.mainRepository.Add(entity);
        public async Task<IEnumerable<User>> Get() => await this.mainRepository.Get();
        public async Task<User> GetByUsername(string username)
        {
            return await this.mainRepository.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Username == username);
        }

        public async Task<UserDTO> Login(UserRequest model)
        {
            var user = await this.GetByUsername(model.Username);

            if (user == null)
            {
                throw new EasyException(HttpStatusCode.NotFound, HttpStatusCode.NotFound.ToString(), "User does not exist!");
            }
            else if (!PasswordHash.ValidatePassword(model.Password, user.Password))
            {
                throw new EasyException(HttpStatusCode.BadRequest, HttpStatusCode.BadRequest.ToString(), "Invalid Password!");
            }

            return MappingProfile.MapperInstance.Map<UserDTO>(user);
        }
    }
}
