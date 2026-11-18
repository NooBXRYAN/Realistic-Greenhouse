using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;



namespace Realistic_Greenhouse.Items
{
    internal class ItemLightWand : Item
    {
        public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handling)
        {
            base.OnHeldInteractStart(slot, byEntity, blockSel, entitySel, firstEvent, ref handling);
            api.Logger.Notification("Block light level: " + api.World.BlockAccessor.GetLightLevel(blockSel.Position, EnumLightLevelType.Sunbrightness));

        }
    }
}
