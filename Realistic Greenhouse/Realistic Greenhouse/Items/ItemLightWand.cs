using Vintagestory.API.Common;

namespace Realistic_Greenhouse.Items;

internal class ItemLightWand : Item
{
    public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handling)
    {
        base.OnHeldInteractStart(slot, byEntity, blockSel, entitySel, firstEvent, ref handling);
        api.Logger.Notification("Block light level: " + api.World.BlockAccessor.GetLightLevel(blockSel.Position, EnumLightLevelType.Sunbrightness));
    }
}