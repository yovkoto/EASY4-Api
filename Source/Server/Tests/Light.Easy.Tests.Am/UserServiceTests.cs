/* kp commented by aymen and nils request 21.11.2023 => we dont have redis / bus / connections to other services also we need to write unit tests
namespace Light.Easy.Tests.Am
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.Am.Domain.DTO;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.BusinessLogic;
    using Light.Easy.Web.AM.DataAccess;
    using Light.Easy.Web.AM.Domain.Models;
    using MassTransit;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Moq;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Xunit;

    [Collection("Database collection")]
    public class UserServiceTests
    {
        private readonly UserService userService;
        private AmFixture fixture;
        private Session session;

        public UserServiceTests(AmFixture fixture)
        {
            this.fixture = fixture;
            this.session = new Session
            {
                UserId = Guid.Parse("d37f4455-305d-4fe1-a609-7426b6c60855"),
            };

            // Arrange
            var accountingRepoMock = new Mock<IAccountRepository>();
            var userRepo = new UserRepository(this.fixture.MemoryDbContext, accountingRepoMock.Object, null);

            var accountingServiceMock = new Mock<IAccountService>();
            var sessionServiceMock = new Mock<ISessionService>();
            var roleRepoMock = new Mock<IRoleRepository>();
            var membershipRepoMock = new Mock<IMembershipRepository>();
            var busMock = new Mock<IBus>();
            var loggerMock = new Mock<ILogger<UserService>>();

            roleRepoMock
                .Setup(x => x.Query())
                .Returns(this.fixture.MemoryDbContext.Role.AsQueryable());

            accountingServiceMock
                .Setup(x => x.GetDealer("99999999"))
                .Returns(Task.FromResult(new DealerDTO()));

            sessionServiceMock
                .Setup(x => x.GetByKeyAsSession(Guid.Parse("4637ad09-89cd-4dea-a44c-b6bc5d9eecdc")))
                .Returns(Task.FromResult(this.session));

            sessionServiceMock
                .Setup(x => x.GetByKey(Guid.Parse("4637ad09-89cd-4dea-a44c-b6bc5d9eecdc")))
                .Returns(Task.FromResult(MappingProfile.MapperInstance.Map<SessionDTO>(this.session)));


            this.userService = new UserService(userRepo, accountingServiceMock.Object, sessionServiceMock.Object, roleRepoMock.Object, membershipRepoMock.Object, busMock.Object, loggerMock.Object);
        }

        [Fact]
        public async void GetUserByKey_NullKey_ThrowsException()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetByKey(null));
        }

        [Fact]
        public async void GetUserByKey_UserExists_ReturnsUserName()
        {
            // Act
            var user = await this.userService.GetByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            // Assert
            Assert.NotNull(user);
            Assert.Equal("John Doe", user.Username);
        }

        [Fact]
        public async void GetUserByKey_UserNotExists_ThrowsException()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetByKey(Guid.Empty));
        }

        [Fact]
        public async void GetUserByUsername_UserExists_ReturnsNotNull()
        {
            // Act
            var user = await this.userService.GetByUsername("John Doe");

            // Assert
            Assert.NotNull(user);
        }

        [Fact]
        public async void GetByUsername_UserNotExists_ThrowsException()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetByUsername("nonexisting"));
        }

        [Fact]
        public async void GetByUsername_UserNotExistsNullUsername_ThrowsException()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetByUsername(null));
        }

        [Fact]
        public async void GetById_UserExists_ReturnsNotNull()
        {
            // Act
            var user = await this.userService.GetById(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            // Assert
            Assert.NotNull(user);
        }

        [Fact]
        public async void GetById_UserNotExists_ThrowsException()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetById(Guid.Empty));
        }

        [Fact]
        public async void GetByVoid_Returns_Correct_Users()
        {
            var users = await this.userService.GetByVoid("99999999");

            Assert.True(users.All(u => u.Void == "99999999"));
        }

        [Fact]
        public async void GetByVoid_Includes_Roles()
        {
            var users = await this.userService.GetByVoid("99999999");

            Assert.NotNull(users.FirstOrDefault()?.Roles);
        }

        [Fact]
        public async void GetByType_Returns_Corect_Users()
        {
            var result = await this.userService.GetByType(5);

            Assert.True(result.All(u => u.TypeId == 5));
        }

        [Fact]
        public async void Get_Returns_Users()
        {
            var users = await this.userService.Get();

            Assert.NotNull(users);
            Assert.NotEmpty(users);
        }

        [Fact]
        public void IsAllowedToAddAccounts_ReturnsFalse()
        {
            var p = EasyPrincipal.ForDemo();
            Assert.False(this.userService.IsAllowedToAddAccounts(p));
        }

        [Fact]
        public void IsAllowedToAddAccounts_ReturnsTrue()
        {
            var p = EasyPrincipal.GetSystem();
            bool isAdmin = p.IsInRole(Roles.PortalAdministrator);
            Assert.True(this.userService.IsAllowedToAddAccounts(p));
        }

        [Fact]
        public async void Add_Vf_User_Without_ManagerId_Throws_Exception()
        {
            var userDto = new UserDTO
            {
                PasswordPreserve = false,
                TypeId = (int)EUserType.vodafone,
                ManagerId = null,
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.Add(userDto));
        }

        [Fact]
        public async void Add_Dealer_With_Invalid_Void_Throws_Exception()
        {
            var userDto = new UserDTO
            {
                PasswordPreserve = false,
                TypeId = (int)EUserType.dealer,
                Void = "1234"
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.Add(userDto));
        }

        [Fact]
        public async void Add_Vf_Or_Admin_With_Existing_Username_Throws_Exception()
        {
            var userDto = new UserDTO
            {
                PasswordPreserve = false,
                TypeId = (int)EUserType.vodafone,
                Void = "1234",
                Username = "John Doe",
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.Add(userDto));

            userDto = new UserDTO
            {
                PasswordPreserve = false,
                TypeId = (int)EUserType.admin,
                Void = "1234",
                Username = "John Doe",
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.Add(userDto));
        }

        [Fact]
        public async void Add_Successfully_Adds_To_Database()
        {
            var username = "Added User 1";
            var userDto = new UserDTO
            {
                PasswordPreserve = false,
                TypeId = (int)EUserType.undefined,
                Void = "99999999",
                Username = username,
            };

            await this.userService.Add(userDto);
            var user = await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(u => u.Username == username);
            Assert.NotNull(user);
        }

        [Fact]
        public async void AddRange_Successfully_Adds_To_Database()
        {
            var users = new List<UserDTO>
            {
                new UserDTO
                {
                    PasswordPreserve = false,
                    TypeId = (int)EUserType.undefined,
                    Void = "99999999",
                    Username = "Added User 2",
                },
                new UserDTO
                {
                    PasswordPreserve = false,
                    TypeId = (int)EUserType.undefined,
                    Void = "99999999",
                    Username = "Added User 3",
                },
                new UserDTO
                {
                    PasswordPreserve = false,
                    TypeId = (int)EUserType.undefined,
                    Void = "99999999",
                    Username = "Added User 4",
                },
            };

            await this.userService.AddRange(users);

            var dbUsers = await this.fixture.MemoryDbContext.User
                .Where(u => u.Username == "Added User 1" ||
                        u.Username == "Added User 2" ||
                        u.Username == "Added User 3")
                .ToListAsync();

            Assert.True(users.Count == dbUsers.Count);
        }

        [Fact]
        public async void ChangePassword_Details_Needed_But_Not_Provided_Throws_Exception()
        {
            var model = new UserChangePasswordRequest
            {
                Details = null,
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.ChangePassword(model, null, true));
        }

        [Fact]
        public async void ChangePassword_Passwords_Do_Not_Match_Throws_Exception()
        {
            var model = new UserChangePasswordRequest
            {
                Details = null,
                PasswordNew = "123",
                PasswordRepeat = "987",
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.ChangePassword(model, null, false));
        }

        [Fact]
        public async void ChangePassword_Invalid_Status_Throws_Exception()
        {
            var model = new UserChangePasswordRequest
            {
                Details = null,
                PasswordNew = "123",
                PasswordRepeat = "123",
            };

            var user = new User
            {
                StatusId = (int)EUserStatus.inactive,
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.ChangePassword(model, user, false));
        }

        [Fact]
        public async void ChangePassword_Invalid_Password_Throws_Exception()
        {
            var model = new UserChangePasswordRequest
            {
                Details = null,
                Password = "999",
                PasswordNew = "1234",
                PasswordRepeat = "1234",
            };

            var user = new User
            {
                StatusId = (int)EUserStatus.resetPassword,
                Password = PasswordManager.CreateHash("123"),
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.ChangePassword(model, user, false));
        }

        [Fact]
        public async void ChangePassword_Changes_Password_Successfully()
        {
            var johnInitPass =
                (await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(u => u.Username == "John Doee"))
                .Password;

            var model = new UserChangePasswordRequest
            {
                Username = "John Doee",
                Details = new UserDetails { },
                Password = "123",
                PasswordNew = "1234",
                PasswordRepeat = "1234",
            };

            await this.userService.ChangePassword(model);

            var johnNewPass =
                (await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(u => u.Username == "John Doee"))
                .Password;

            Assert.NotEqual(johnInitPass, johnNewPass);
        }

        [Fact]
        public async void ChangeStatus_Does_Actually_Change_Status()
        {
            var request = new UserChangeStatusRequest
            {
                Username = "John Doe",
                StatusId = 1234,
            };

            await this.userService.ChangeStatus(request);

            var user = await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(u => u.Username == "John Doe");
            Assert.Equal(1234, user.StatusId);
        }

        [Fact]
        public async void Exists_Returns_True()
        {
            var result = await this.userService.Exists(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            Assert.True(result);
        }

        [Fact]
        public async void Exists_Returns_False()
        {
            var result = await this.userService.Exists(Guid.NewGuid());

            Assert.False(result);
        }

        [Fact]
        public async void RemoveByUsername_Removes_Correct_User()
        {
            await this.userService.RemoveByUsername("Delete John Doe");

            var user = await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(u => u.Username == "Delete John Doe");

            Assert.Null(user);
        }

        [Fact]
        public async void RemoveByKey_Removes_Correct_User()
        {
            await this.userService.RemoveByKey(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            var user = await this.fixture.MemoryDbContext.User
                .FirstOrDefaultAsync(u => u.Id == Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));

            Assert.Null(user);
        }

        [Fact]
        public async void RemoveByKey_No_Key_Throws_Exception()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.RemoveByKey());
        }

        [Fact]
        public async void RemoveByKey_Wrong_Key_Throws_Exception()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.RemoveByKey(Guid.NewGuid()));
        }

        [Fact]
        public async void Update_Not_Existing_User_Throws_Exception()
        {
            var userDto = new UserDTO
            {
                Id = Guid.NewGuid(),
            };

            await Assert.ThrowsAsync<EasyException>(() => userService.Update(userDto));
        }

        [Fact]
        public async void Update_Successfully_Updates_User()
        {
            var userDto = new UserDTO
            {
                Username = "John Doe",
                Void = "Update Void",
            };

            await userService.Update(userDto);

            var dbUser = await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(u => u.Username == "John Doe");

            Assert.Equal("Update Void", dbUser.Void);
        }

        [Fact]
        public async void UsernameReserved_Returns_True()
        {
            var result = await this.userService.UsernameReserved("John Doe");

            Assert.True(result);
        }

        [Fact]
        public async void UsernameReserved_Returns_False()
        {
            var result = await this.userService.UsernameReserved("Does not exist");

            Assert.False(result);
        }

        [Fact]
        public async void ResetPassword_User_Inactive_Throws_Exception()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.ResetPassword("Inactive John Doe"));
        }

        [Fact]
        public async void ResetPassword_Does_Indeed_Reset_Password()
        {
            await this.userService.ResetPassword("John Doe");

            var user = await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(x => x.Username == "John Doe");

            Assert.Equal(Defaults.DefaultPassword, user.Password);
            Assert.Equal(EUserStatus.resetPassword, user.Status);
        }

        [Fact]
        public async void Login_No_Details_Throws_Exception()
        {
            var model = new UserLoginRequest();

            await Assert.ThrowsAsync<EasyException>(() => this.userService.Login(model));
        }

        [Fact]
        public async void Login_User_Status_BlockedPw_Throws_Exception()
        {
            var model = new UserLoginRequest
            {
                Username = "Blocked Pass John Doe",
                Details = new UserDetails(),
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.Login(model));
        }

        [Fact]
        public async void Login_User_Status_BlockedFraud_Throws_Exception()
        {
            var model = new UserLoginRequest
            {
                Username = "Blocked Fraud John Doe",
                Details = new UserDetails(),
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.Login(model));
        }

        [Fact]
        public async void Login_Inactive_User_Throws_Exception()
        {
            var model = new UserLoginRequest
            {
                Username = "Inactive John Doe",
                Details = new UserDetails(),
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.Login(model));
        }

        [Fact]
        public async void AppendDealer_Does_Append_Dealer()
        {
            var dto = new UserLoginDTO
            {
                Username = "99999999-000",
                Void = "99999999"
            };

            await this.userService.AppendDealer(dto);

            Assert.NotNull(dto.Dealer);
        }

        [Fact]
        public async void SetPenalties_User_Blocked_For_Some_Seconds()
        {
            var user = await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(x => x.Username == "John Doe");

            user.PwTryCounter = 4;

            await this.userService.SetPenalties(user);

            Assert.True(user.PwTryBlocked != 0);
            Assert.NotNull(user.PwTryBlockedTime);
            Assert.True(user.PwTryBlockedTime > DateTime.Now);
        }

        [Fact]
        public async void SetPenalties_User_Completely_Blocked()
        {
            var user = await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(x => x.Username == "John Doe");

            user.PwTryCounter = 10;

            await this.userService.SetPenalties(user);

            Assert.Equal(EUserStatus.blockedPw, user.Status);
        }

        [Fact]
        public async void ActivateUser_Caller_Void_Null_Throws_Exception()
        {
            var model = new UserActivationRequest
            {
                Void = "99999999",
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.ActivateUser(model));
        }

        [Fact]
        public async void ActivateUser_Model_Void_Null_Throws_Exception()
        {
            var model = new UserActivationRequest();

            await Assert.ThrowsAsync<EasyException>(() => this.userService.ActivateUser(model, "99999999"));
        }

        [Fact]
        public async void ActivateUser_Activates_User()
        {
            var model = new UserActivationRequest
            {
                Void = "99999999",
                Username = "John Doee",
            };

            await this.userService.ActivateUser(model, "99999999");
            var user = await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(u => u.Username == "John Doee");

            Assert.Equal((int)EUserStatus.active, user.StatusId);
        }

        [Fact]
        public async void DeactivateUser_Caller_Void_Null_Throws_Exception()
        {
            var model = new UserDeactivationRequest
            {
                Void = "99999999",
            };

            await Assert.ThrowsAsync<EasyException>(() => this.userService.DeactivateUser(model));
        }

        [Fact]
        public async void DeactivateUser_Model_Void_Null_Throws_Exception()
        {
            var model = new UserDeactivationRequest();

            await Assert.ThrowsAsync<EasyException>(() => this.userService.DeactivateUser(model, "99999999"));
        }

        [Fact]
        public async void DeactivateUser_Activates_User()
        {
            var model = new UserDeactivationRequest
            {
                Void = "99999999",
                Username = "John Doee",
            };

            await this.userService.DeactivateUser(model, "99999999");
            var user = await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(u => u.Username == "John Doee");

            Assert.Equal((int)EUserStatus.blockedManual, user.StatusId);
        }

        [Fact]
        public async void UnassignFromRole_Removes_Role()
        {
            var user = await this.fixture.MemoryDbContext.User.FirstOrDefaultAsync(u => u.Username == "Delete John Doe");

            await this.userService.UnassignFromRole(user, "TestRole");

            Assert.True(!user.Memberships.Any(x => x.RoleId == Guid.Parse("cc96ad0a-b477-4f38-9a59-03003cf252ae")));
        }

        [Fact]
        public async void GetNextUsername_Returns_Correct_Result()
        {
            var result = await this.userService.GetNextUsername("00000000");
            Assert.Equal("00000000-010", result);
        }

        [Fact]
        public async void LoginAs_Request_User_Null_Throws_Exception()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.LoginAs(Guid.Parse("4637ad09-89cd-4dea-a44c-b6bc5d9eecdc"), "", ""));
        }

        [Fact]
        public async void LoginAs_Request_User_Not_Superuser_Throws_Exception()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.LoginAs(Guid.Parse("4637ad09-89cd-4dea-a44c-b6bc5d9eecdc"), "John Doe", ""));
        }

        [Fact]
        public async void LoginAs_Updates_Session()
        {
            var res = await this.userService.LoginAs(Guid.Parse("4637ad09-89cd-4dea-a44c-b6bc5d9eecdc"), "John Doee", "John Doe");

            Assert.Equal("John Doe", res.Username);
            Assert.Equal(session.UserIdAs, Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"));
        }

        [Fact]
        public async void GetTargets_Not_Superuser_Throws_Exception()
        {
            var result = await this.userService.GetTargets(Guid.Parse("4637ad09-89cd-4dea-a44c-b6bc5d9eecdc"));

            Assert.NotNull(result);
        }

        [Fact]
        public async void GetPositions_Returns_Postitions()
        {
            var positions = await this.userService.GetPositions();

            Assert.NotEmpty(positions);
        }

        [Fact]
        public async void GetStatuses_Returns_Statuses()
        {
            var statuses = await this.userService.GetStatuses();

            Assert.NotEmpty(statuses);
        }

        [Fact]
        public async void GetIdByUsername_User_Not_Found_Throws_Exception()
        {
            await Assert.ThrowsAsync<EasyException>(() => this.userService.GetIdByUsername("wrong"));
        }

        [Fact]
        public async void GetIdByUsername_Returns_Correct_Id()
        {
           var result = await this.userService.GetIdByUsername("John Doe");

            Assert.Equal(Guid.Parse("1fde4b21-6cd4-4151-a16c-eb8e9903f1ce"), result);
        }
    }
}
*/