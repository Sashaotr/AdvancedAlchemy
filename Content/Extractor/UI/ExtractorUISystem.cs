using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using AdvancedAlchemy.Content.UI;
using AdvancedAlchemy.Content.TileEntities;

namespace AdvancedAlchemy.Content.Extractor.UI
{
    public class ExtractorUISystem : ModSystem
    {
        public static UserInterface Interface;
        public static ExtractorUIState UIState;
        private GameTime _lastUpdateUiGameTime;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                Interface = new UserInterface();
                UIState = new ExtractorUIState();
                UIState.Activate();
            }
        }

        public override void Unload()
        {
            ExtractorVisualTextureCache.Unload();

            Interface = null;
            UIState = null;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            _lastUpdateUiGameTime = gameTime;

            if (Interface?.CurrentState != null && !Main.playerInventory)
            {
                Interface.SetState(null);
                UIState.ActiveEntity = null;
            }

            if (Interface?.CurrentState != null)
                Interface.Update(gameTime);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int inventoryLayer = layers.FindIndex(
                layer => layer.Name.Equals("Vanilla: Inventory")
            );

            if (inventoryLayer != -1)
            {
                layers.Insert(
                    inventoryLayer,
                    new LegacyGameInterfaceLayer(
                        "AdvancedAlchemy: Extractor UI",
                        delegate
                        {
                            if (_lastUpdateUiGameTime != null &&
                                Interface?.CurrentState != null)
                            {
                                Interface.Draw(
                                    Main.spriteBatch,
                                    _lastUpdateUiGameTime
                                );
                            }

                            return true;
                        },
                        InterfaceScaleType.UI
                    )
                );
            }
        }

        public static void Open(ExtractorTileEntity entity)
        {
            if (Main.dedServ)
                return;

            UIState.ActiveEntity = entity;
            Interface.SetState(UIState);
            Main.playerInventory = true;
        }

        public static void Close()
        {
            if (Main.dedServ)
                return;

            UIState.ActiveEntity = null;
            Interface.SetState(null);
        }
    }
}