using UnityEngine;

public class SaveManager : MonoBehaviour
{
	public static SaveManager Instance;

	[SerializeField] private AchievementsSO m_achievementsSO;

	private void Awake()
	{
		Instance = this;
		Load();
	}

	private void OnDestroy()
	{
		Save(m_achievementsSO.Stats);
	}

	public void Save(AchievementsSO.AchievementStats stats)
	{
		m_achievementsSO.UpdateAchievements(stats);
		PlayerPrefs.SetInt("PuzzlesCompleted", stats.PuzzlesCompleted);
		PlayerPrefs.SetInt("LargestPuzzleCompleted_X",
			stats.LargestPuzzleCompleted.x
		);
		PlayerPrefs.SetInt("LargestPuzzleCompleted_Y",
			stats.LargestPuzzleCompleted.y
		);
		PlayerPrefs.SetFloat("FastestTime", stats.FastestTime);
		PlayerPrefs.Save();
	}

	private void Load()
	{
		int puzzlesCompleted = PlayerPrefs.GetInt("PuzzlesCompleted");

		int largestPuzzleX = PlayerPrefs.GetInt("LargestPuzzleCompleted_X");
		int largestPuzzleY = PlayerPrefs.GetInt("LargestPuzzleCompleted_Y");
		Vector2Int largestPuzzleCompleted = new Vector2Int(largestPuzzleX, largestPuzzleY);

		float fastestTime = PlayerPrefs.GetFloat("FastestTime");

		AchievementsSO.AchievementStats stats = new AchievementsSO.AchievementStats()
		{
			PuzzlesCompleted = puzzlesCompleted,
			LargestPuzzleCompleted = largestPuzzleCompleted,
			FastestTime = fastestTime
		};
	}
}