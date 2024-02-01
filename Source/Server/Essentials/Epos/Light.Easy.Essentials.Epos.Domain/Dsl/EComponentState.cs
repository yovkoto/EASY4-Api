namespace Light.Easy.Essentials.Epos.Domain.Dsl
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
