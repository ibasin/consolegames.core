namespace Robotron2084
{
    public class LevelManifest
    {
        #region Constructors

        public LevelManifest(int numberOfElectrodes, int numberOfGrunts, int numberOfEnforcers, int numberofHulks, int minSpawnDistance)
        {
            NumberOfElectrodes = numberOfElectrodes;
            NumberOfGrunts = numberOfGrunts;
            NumberOfEnforcers = numberOfEnforcers;
            NumberOfHulks = numberofHulks;
            MinSpawnDistance = minSpawnDistance;
        }
        #endregion

        #region Properties
        public int NumberOfElectrodes { get; set; }
        public int NumberOfGrunts { get; set; }
        public int NumberOfEnforcers { get; set; }
        public int NumberOfHulks { get; set; }
        public int MinSpawnDistance { get; set; }
        #endregion
    }
}
