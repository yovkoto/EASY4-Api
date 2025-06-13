namespace Light.Easy.Domain.Common.Enums
{
    using System.ComponentModel;

    public enum EEmailType
    {
        [Description("Layout")]
        Layout = 0,

        [Description("CancellationRelease")]
        CancellationRelease = 1,

        [Description("CancellationReminder")]
        CancellationReminder = 2,

        [Description("DeleteUser")]
        DeleteUser = 3,

        [Description("Fraud")]
        Fraud = 4,

        [Description("nginxRestart")]
        NginxRestart = 5,

        [Description("Password")]
        Password = 6,

        [Description("Password7Days")]
        Password7Days = 7,

        [Description("Raw")]
        Raw = 8,

        [Description("RawSubject")]
        RawSubject = 9,

        [Description("ResetPassword")]
        ResetPassword = 10,

        [Description("TemoInitial.otelo.dyn")]
        TemoInitialOteloDyn = 11,

        [Description("TemoInitial.vf.dyn")]
        TemoInitialVfDyn = 12,

        [Description("TemoReminder.dyn")]
        TemoReminderDyn = 13,

        [Description("TemoReminder.otelo.dyn")]
        TemoReminderOteloDyn = 14,

        [Description("TemoReminder.vf.dyn")]
        TemoReminderVfDyn = 15,

        [Description("Welcome")]
        Welcome = 16,

        [Description("LoadBalancerWarning")]
        LoadBalancerWarning = 17,

        [Description("BlockInactiveUserReminder")]
        BlockInactiveUserReminder = 18,
    }
}
