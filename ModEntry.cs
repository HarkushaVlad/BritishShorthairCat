using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley.GameData.Pets;

namespace PupsikCat;

public class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        helper.Events.Content.AssetRequested += OnAssetRequested;
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo("Data/Pets"))
        {
            e.Edit(asset =>
            {
                var pets = asset.AsDictionary<string, PetData>().Data;
                pets["Cat"].Breeds.Add(new PetBreed
                {
                    Id = "Reprodudix.PupsikCat",
                    Texture = "Animals/PupsikCat",
                    IconTexture = "Animals/PupsikCatIcon",
                    IconSourceRect = new Rectangle(0, 0, 16, 16),
                    VoicePitch = 0.8f
                });
            });
        }

        if (e.NameWithoutLocale.IsEquivalentTo("Animals/PupsikCat"))
        {
            e.LoadFromModFile<Microsoft.Xna.Framework.Graphics.Texture2D>(
                "assets/PupsikCat.png", AssetLoadPriority.Medium
            );
        }

        if (e.NameWithoutLocale.IsEquivalentTo("Animals/PupsikCatIcon"))
        {
            e.LoadFromModFile<Microsoft.Xna.Framework.Graphics.Texture2D>(
                "assets/PupsikCatIcon.png", AssetLoadPriority.Medium
            );
        }
    }
}