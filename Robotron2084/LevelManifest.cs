namespace Robotron2084
{
    public class LevelManifest
    {
        #region Constructors

        public LevelManifest(int numberOfGrunts, int minSpawnDistance)
        {
            NumberOfGrunts = numberOfGrunts;
            MinSpawnDistance = minSpawnDistance;
        }
        #endregion

        #region Properties
        public int NumberOfGrunts { get; set; }
        public int MinSpawnDistance { get; set; }
        #endregion
    }
}
