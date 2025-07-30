namespace Light.Easy.Domain.Common.Enums
{
    /// <summary>
    /// from otelo
    /// </summary>
    public enum EDocumentType
    {
        undefined = 0,
        bill = 1,
        evn = 2,
        dunning = 3,
        contract = 4,
        contractsummary = 5,

        boniCheck = 6,

        IdSignedContract = 10,
        IdCardFront = 11,
        IdCardBack = 12,
        IdCardResidence = 13,
        IdQrCode = 14,

        sepa = 15,
        bew = 16,
        IdAdditional = 17,
        contractTv = 18,

        IdNowArchiveAzure = 19,
    }
}
