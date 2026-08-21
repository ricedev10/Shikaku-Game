using System;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "AchievementsSO", menuName = "AchievementsSO")]
public class AchievementsSO : ScriptableObject
{
	[Serializable]
	public struct AchievementStats
	{
		public int PuzzlesCompleted;
		public Vector2Int LargestPuzzleCompleted;
		public float FastestTime;
	}

	public event UnityAction OnValuesUpdated;
	public AchievementStats Stats;

	public void UpdateAchievements(AchievementStats achievements)
	{
		Stats = achievements;
		OnValuesUpdated?.Invoke();
	}
}