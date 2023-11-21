namespace Light.Easy.Domain.Common.Enums
{
    public enum EFraudRules
    {
        Undefiend = 0,
        /* if set canlogin and block will occure */
        Block = 1,
        /* 2 - 16 pw mask */
        Vf = 2,
        Vfb = 4,
        Otelo = 8,
        Dsl = 16,
        /* mtan required */
        MtanVodafone = 128,
        MtanOtelo = 256,
        MtanVodafoneBusiness = 512,
        /* repalces CustomerAuthMTan*/
        MTan = 1024,
        /* replaces CustomerLoginNoPass */
        NoPass = 2048,
        /* replaces role LightMaster */
        Skip = 65536
    }
}
