using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Items.Materials.Masses;

namespace AdvancedAlchemy.Content.Items.Materials.Extracts
{
    public class FireblossomExtract: Extract
    {
        public override int SourceMassType => ModContent.ItemType<FireblossomMass>();
    }
}