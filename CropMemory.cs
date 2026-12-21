
using System.Collections.Generic;

namespace AIAutoPlayer
{
    public class CropMemory
    {
        private readonly Dictionary<string, int> cropCounts =
            new Dictionary<string, int>();

        public void Update(List<string> cropIds)
        {
            cropCounts.Clear();

            foreach (string id in cropIds)
            {
                if (string.IsNullOrEmpty(id))
                    continue;

                if (!cropCounts.ContainsKey(id))
                    cropCounts[id] = 0;

                cropCounts[id]++;
            }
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
    }
}
