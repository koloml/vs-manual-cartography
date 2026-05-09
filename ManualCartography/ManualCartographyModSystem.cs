using ManualCartography.Items;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace ManualCartography;

public class ManualCartographyModSystem : ModSystem
{
    public override void Start(ICoreAPI api)
    {
        api.RegisterItemClass(Mod.Info.ModID + ".itemcompass", typeof(ItemCompass));
    }
}
