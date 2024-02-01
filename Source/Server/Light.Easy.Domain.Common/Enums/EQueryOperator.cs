namespace Light.Easy.Domain.Common.Enums
{
    public enum EQueryOperator
    {
        undefined = 0,
        equal = 1,
        notequal = 2,
        like = 4,
        greaterThen = 8,
        lowerThen = 16,
        @in = 32
    }
}
