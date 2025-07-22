namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.AM.Domain;
    using System.Collections.Generic;

    public class AccountBookingPackageType : BaseEntityName<int>
    {
    }

    public class AccountStatusType : BaseEntityName<string>
    {
        public ICollection<Account> Accounts { get; set; }
    }

    public class UserStatusType : BaseEntityName<int>
    {
        public virtual ICollection<User> Users { get; set; }
    }

    public class UserPositionType : BaseEntityName<int>
    {
        public virtual ICollection<User> Users { get; set; }

        public virtual ICollection<VodafoneController> VodafoneControllers { get; set; }
    }

    public class TanType : BaseEntityName<int>
    {
    }

    public class SalutationType : BaseEntityName<int>
    {
        public virtual ICollection<User> Users { get; set; }
    }

    public class AccountType : BaseEntityName<int>
    {
        public ICollection<Account> Accounts { get; set; }
    }

    public class UserType : BaseEntityName<int>
    {
        public virtual ICollection<User> Users { get; set; }
    }

    public class AccountRegionType : BaseEntityName<string>
    {
        public ICollection<Account> Accounts { get; set; }
    }

    public class AccountFilterType : BaseEntityName<int>
    {
        public ICollection<UserAccountFilter> UserAccountFilter { get; set; }
    }
}
