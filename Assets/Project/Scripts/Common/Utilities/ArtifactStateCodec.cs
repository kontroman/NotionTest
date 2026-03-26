using System;
using System.Text;

namespace NotionTestwork.Common.Utilities
{
    public static class ArtifactStateCodec
    {
        public static string Encode(bool[] states, int totalArtifacts)
        {
            if (states == null || states.Length == 0)
                return new string('0', Math.Max(0, totalArtifacts));

            var length = Math.Max(totalArtifacts, states.Length);
            var builder = new StringBuilder(length);

            for (var i = 0; i < length; i++)
                builder.Append(i < states.Length && states[i] ? '1' : '0');

            return builder.ToString();
        }

        public static bool[] Decode(string encodedStates, int totalArtifacts)
        {
            var length = Math.Max(0, totalArtifacts);
            var states = new bool[length];

            if (string.IsNullOrEmpty(encodedStates))
                return states;

            for (var i = 0; i < length && i < encodedStates.Length; i++)
                states[i] = encodedStates[i] == '1';

            return states;
        }

        public static int CountCollected(bool[] states)
        {
            if (states == null)
                return 0;

            var count = 0;
            for (var i = 0; i < states.Length; i++)
            {
                if (states[i])
                    count++;
            }

            return count;
        }
    }
}
