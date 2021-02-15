namespace Light.Easy.Domain.Shared.Enums
{
    public enum ERequestState
    {
        undefined = 0, 
        running = 1,
        failed = 2,
        done = 4,
        timeout = 8,
        finalize = 16
    }
}
