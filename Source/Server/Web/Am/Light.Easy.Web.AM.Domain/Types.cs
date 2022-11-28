namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;

    public class AccountBookingPackageType : BaseEntityName<int> { }

    public class UserStatusType : BaseEntityName<int> { }

    public class UserPositionType : BaseEntityName<int>
    {
        public virtual ICollection<User> Users { get; set; }

        public virtual ICollection<VodafoneController> VodafoneControllers { get; set; }
    }

    public class TanType : BaseEntityName<int> { }

    public class SalutationType : BaseEntityName<int>
    {
        public virtual ICollection<User> Users { get; set; }
    }

    public class AccountRegionType : BaseEntityName<int>
    {
        public string ShortName { get; set; }

        public ICollection<Account> Accounts { get; set; }
    }
}
