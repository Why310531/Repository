
using System.Linq;
using StardewValley;

namespace AIAutoPlayer
{
    public class CropScanner
    {
        public int CountCrops()
        {
            if (Game1.currentLocation == null)
                return 0;

            return Game1.currentLocation.terrainFeatures.Values
                .Count(feature => feature is StardewValley.TerrainFeatures.HoeDirt dirt
                    && dirt.crop != null);
        }

        public int CountReadyCrops()
        {
            if (Game1.currentLocation == null)
                return 0;

            return Game1.currentLocation.terrainFeatures.Values
                .Count(feature => feature is StardewValley.TerrainFeatures.HoeDirt dirt
                    && dirt.crop != null
                    && dirt.crop.currentPhase.Value >= dirt.crop.phaseDays.Count - 1
                    && dirt.crop.fullyGrown.Value);
        }
    }
}
