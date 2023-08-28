namespace Light.Easy.Dsl.Domain
{
    public enum EComponentState
    {
        Undefined = 0,
        Visible = 1,
        Hidden = 2,
        Processing = 4,
        NextStep = 8,

        Positive = 16,
        Negative = 32,
        Neutral = 64,

        Check = 128
    }
}
