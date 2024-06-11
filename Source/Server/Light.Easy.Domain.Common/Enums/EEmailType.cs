namespace Light.Easy.Domain.Common.Enums
{
    using System.ComponentModel;

    public enum EEmailType
    {
        [Description("CancellationRelease")]
        CancellationRelease,

        [Description("CancellationReminder")]
        CancellationReminder,

        [Description("DeleteUser")]
        DeleteUser,

        [Description("Fraud")]
        Fraud,

        [Description("nginxRestartn")]
        NginxRestart,

        [Description("Password")]
        Password,

        [Description("Password7Days")]
        Password7Days,

        [Description("Raw")]
        Raw,

        [Description("RawSubject")]
        RawSubject,

        [Description("ResetPassword")]
        ResetPassword,

        [Description("TemoInitial.otelo.dyn")]
        TemoInitialOteloDyn,

        [Description("TemoInitial.vf.dyn")]
        TemoInitialVfDyn,

        [Description("TemoReminder.dyn")]
        TemoReminderDyn,

        [Description("TemoReminder.otelo.dyn")]
        TemoReminderOteloDyn,

        [Description("TemoReminder.vf.dyn")]
        TemoReminderVfDyn,

        [Description("Welcome")]
        Welcome,

        [Description("LoadBalancerWarning")]
        LoadBalancerWarning,
    }
}
