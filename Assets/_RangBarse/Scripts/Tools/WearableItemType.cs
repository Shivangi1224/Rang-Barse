namespace RangBarse.Tools
{
    /// <summary>
    /// Identifiers for the 7 wearable &amp; interactive Holi equipment items (27–33).
    /// </summary>
    public enum WearableItemType
    {
        None = 0,
        FacePaintGlitterGel = 27,
        ColorMagicWaterTablet = 28,
        HoliWig = 29,
        HoliMask = 30,
        HoliHatCap = 31,
        PartyBlowoutWhistle = 32,
        ProtectiveGoggles = 33
    }

    /// <summary>
    /// Equipment slot categories supported by <see cref="WearableEquipmentController"/>.
    /// </summary>
    public enum WearableSlot
    {
        Face = 0,
        Head = 1,
        Eyes = 2,
        WaterAdditive = 3,
        SoundTool = 4
    }
}
