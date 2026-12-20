using UnityEngine;


namespace LostIsland.Match
{

    [CreateAssetMenu(fileName = "MatchSettings", menuName = "MatchSettings", order = 0)]
    public class MatchSettings : ScriptableObject
    {
        public int MinPlayer = 2;
        public float CountdownSeconds = 10;
    }

}
