
using System.Collections.Generic;
using StardewValley;

namespace AIAutoPlayer
{
    public class CropScanner
    {
        public int CountCrops()
        {
            if (Game1.currentLocation == null)
                return 0;

            int count = 0;

            foreach (var feature in Game1.currentLocation.terrainFeatures.Values)
            {
                if (feature is StardewValley.TerrainFeatures.HoeDirt dirt
                    && dirt.crop != null)
                {
                    count++;
                }
            }

            return count;
        }

        public int CountReadyCrops()
        {
            if (Game1.currentLocation == null)
                return 0;

            int count = 0;

            foreach (var feature in Game1.currentLocation.terrainFeatures.Values)
            {
                if (feature is StardewValley.TerrainFeatures.HoeDirt dirt
                    && dirt.crop != null
                    && dirt.crop.fullyGrown.Value)
                {
                    count++;
                }
            }

            return count;
        }

        public List<string> GetCropNames()
        {
            List<string> names = new List<string>();

            if (Game1.currentLocation == null)
                return names;

            foreach (var feature in Game1.currentLocation.terrainFeatures.Values)
            {
                if (feature is StardewValley.TerrainFeatures.HoeDirt dirt
                    && dirt.crop != null)
                {
                    names.Add(dirt.crop.GetData().Name);
                }
            }

            return names;
        }
    }
}
