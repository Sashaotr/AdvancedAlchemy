using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Items.Materials.Masses;

namespace AdvancedAlchemy.Content.Items.Materials.Extracts
{
    public class WaterleafExtract : Extract
    {
        public override int SourceMassType => ModContent.ItemType<WaterleafMass>();
    }
}