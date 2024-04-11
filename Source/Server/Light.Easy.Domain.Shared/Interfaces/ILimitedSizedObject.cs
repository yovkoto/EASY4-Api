namespace Light.Easy.Domain.Shared.Interfaces
{
    public interface ILimitedSizedObject<T>
    {
        int GetSize();

        T MeasureAndTruncateObject(int maxSizeInBytes = 262144);
    }
}
