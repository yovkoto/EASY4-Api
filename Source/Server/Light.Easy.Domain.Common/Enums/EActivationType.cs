namespace Light.Easy.Domain.Common.Enums
{
    public enum EActivationType
    {
        undefined = 0,
        actDefault = 1,
        portDefault = 2,
        portPre = 4,
        updateContract = 8, // existingCustomer = 8,
        partnerCard = 16,
        cancellation = 32,
        bookService = 64,
        creditDebitChange = 128,
        partnerCardPortation = 256,
        belatedPorting = 512,
        prolongationRed = 1024, // Ask Fredy if we need this
        multiSimBooking = 2048, // Ask Fredy
        vvlMitVfHardware = 4096,
        dcChangePartnerCard = 8192,
        removeService = 16384
    }
}