namespace Light.Easy.Ds.Domain.Constants
{
    using System;

    // this will be used to determine which backup to use -> https://lightds.atlassian.net/browse/LDEV-1002.
    [Flags]
    public enum EDsBackups
    {
        None = 0,
        Azure = 1,
        Pares = 2,
        Light = 4
    }

    public class DsBackupsSettings
    {
        public EDsBackups Backup { get; set; }
    }
}
