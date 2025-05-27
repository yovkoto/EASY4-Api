using Light.Easy.Domain.Data.DTO;

public static class HardwareCacheHelper
{
    public static string GetHardwareCacheId(HardwareGroupedByKeyAndBrand hw)
    {
        return hw.CombinedKey.Split('!')[0];
    }

    public static string GetHardwareCacheBrandKey(HardwareGroupedByKeyAndBrand hw)
    {
        return hw.CombinedKey.Split('!')[1];
    }
}
