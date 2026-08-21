using TMPro;
using UnityEngine;

namespace UI
{
	public class AchievementsView : View
	{
		[SerializeField] private AchievementsSO m_achievements;

		[SerializeField] private TextMeshProUGUI m_puzzlesCompletedText;
		[SerializeField] private TextMeshProUGUI m_largestPuzzleCompletedText;
		[SerializeField] private TextMeshProUGUI m_fastestTimeText;


		private void Awake()
		{
			UpdateAchievements();
			m_achievements.OnValuesUpdated += UpdateAchievements;
		}

		private void UpdateAchievements()
		{
			AchievementsSO.AchievementStats stats = m_achievements.Stats;
			int puzzlesCompleted = stats.PuzzlesCompleted;
			Vector2Int largestPuzzle = stats.LargestPuzzleCompleted;
			float fastestTime = stats.FastestTime;

			m_puzzlesCompletedText.text = puzzlesCompleted.ToString();
			m_largestPuzzleCompletedText.text = $"{largestPuzzle.x} x {largestPuzzle.y}";
			m_fastestTimeText.text = fastestTime <= 0 ? "-" : fastestTime.ToString();
		}
	}
}