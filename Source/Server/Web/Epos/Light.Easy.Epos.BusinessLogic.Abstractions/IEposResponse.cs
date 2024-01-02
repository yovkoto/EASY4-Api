namespace Light.Easy.Epos.BusinessLogic.Abstractions
{
    /// <summary>
    /// Use this interface to communicate between EPOS MS and EPOS user(eg. vf dsl).
    /// </summary>
    public interface IEposResponse
    {
        /// <summary>
        /// Will contain the xml data as it was delivered.
        /// </summary>
        string Data { get; set; }

        /// <summary>
        /// Represents the unique AuftragsId.
        /// </summary>
        string TaskId { get; set; }
    }
}
