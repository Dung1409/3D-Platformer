using System;

[Serializable]
public class LevelProcess
{
    public int current_level;
    public UnlockedLevel[] unlocked_levels;

}
[Serializable]
public class UnlockedLevel
{
    public int id;
    public bool completed;
}
