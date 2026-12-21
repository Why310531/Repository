
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;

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
                if (feature is HoeDirt dirt && dirt.crop != null)
                    count++;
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
                if (feature is HoeDirt dirt &&
                    dirt.crop != null &&
                    dirt.crop.fullyGrown.Value)
                {
                    count++;
                }
            }

            return count;
        }

        public List<string> GetCropIds()
        {
            List<string> cropIds = new List<string>();

            if (Game1.currentLocation == null)
                return cropIds;

            foreach (var feature in Game1.currentLocation.terrainFeatures.Values)
            {
                if (feature is HoeDirt dirt && dirt.crop != null)
                {
                    string cropId = dirt.crop.forageCrop.Value
                        ? dirt.crop.whichForageCrop.Value
                        : dirt.crop.netSeedIndex.Value;

                    if (!string.IsNullOrEmpty(cropId))
                        cropIds.Add(cropId);
                }
            }

            return cropIds;
        }

        public List<Point> GetCropPositions()
        {
            List<Point> positions = new List<Point>();

            if (Game1.currentLocation == null)
                return positions;

            foreach (var pair in Game1.currentLocation.terrainFeatures.Pairs)
            {
                if (pair.Value is HoeDirt dirt && dirt.crop != null)
                    positions.Add(pair.Key);
            }

            return positions;
        }
    }
}
