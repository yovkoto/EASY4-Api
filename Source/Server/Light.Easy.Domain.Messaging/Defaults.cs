namespace Light.Easy.Domain.Messaging
{
    public static class Defaults
    {
        /// <summary>
        /// Gives the amount of milliseconds after which a sage will terminate autmatically.
        /// </summary>
        public const int TimeoutSaga = 5_000;

        /// <summary>
        /// Max allowed bytes to be published through the bus.
        /// </summary>
        public const int MaxMessageSize = 256_000;
    }
}
