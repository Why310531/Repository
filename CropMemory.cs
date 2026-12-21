
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace AIAutoPlayer
{
    public class CropMemory
    {
        private readonly Dictionary<string, int> cropCounts =
            new Dictionary<string, int>();

        private readonly List<Point> cropPositions =
            new List<Point>();

        public void Update(
            List<string> cropIds,
            List<Point> positions)
        {
            cropCounts.Clear();
            cropPositions.Clear();

            foreach (string id in cropIds)
            {
                if (string.IsNullOrEmpty(id))
                    continue;

                if (!cropCounts.ContainsKey(id))
                    cropCounts[id] = 0;

                cropCounts[id]++;
            }

            if (positions != null)
                cropPositions.AddRange(positions);
        }

        public int GetCount(string cropId)
        {
            if (cropCounts.TryGetValue(cropId, out int count))
                return count;

            return 0;
        }

        public Dictionary<string, int> GetAll()
        {
            return new Dictionary<string, int>(cropCounts);
        }

        public List<Point> GetPositions()
        {
            return new List<Point>(cropPositions);
        }
    }
}
