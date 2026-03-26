namespace NotionTestwork.Core
{
    public sealed class RoomStateSnapshot
    {
        public RoomStateSnapshot(MatchState matchState, int collectedCount, int totalArtifacts, bool[] artifactStates)
        {
            MatchState = matchState;
            CollectedCount = collectedCount;
            TotalArtifacts = totalArtifacts;
            ArtifactStates = artifactStates;
        }

        public MatchState MatchState { get; }

        public int CollectedCount { get; }

        public int TotalArtifacts { get; }

        public bool[] ArtifactStates { get; }

        public bool IsArtifactCollected(int artifactId)
        {
            return artifactId >= 0 && artifactId < ArtifactStates.Length && ArtifactStates[artifactId];
        }
    }
}
