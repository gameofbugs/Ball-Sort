using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "LevelData/Data")]
public class LevelData : ScriptableObject
{
    public int CurentLevel;
    public int TubeCapacity;
    public int NumberOfTubes;
    public int NumberOfEmptyTubes;
}
