using TMPro;
using UnityEngine;

namespace UI
{
	public class GameFinishView : View
	{
		[SerializeField] private ShikakuBoard m_shikakuBoard;
		[SerializeField] private string m_timeCompletedPrefix = "<b>Time Completed:</b>";
		[SerializeField] private TextMeshProUGUI m_timeCompletedText;
		[SerializeField] private string[] m_randomMessages;
		[SerializeField] private TextMeshProUGUI m_randomizedText;

		public void OnPuzzleCompleted()
		{
			// set a random text
			m_randomizedText.text = m_randomMessages[
				Random.Range(0, m_randomMessages.Length)];

			// update elapsed time to complete
			float elapsedTime = m_shikakuBoard.GetTimePlayed();
			string time = "";
			if (elapsedTime >= 60 * 60)
			{
				time += $"{Mathf.FloorToInt(elapsedTime / 60 / 60)} hour{(elapsedTime < 60 * 60 ? "" : "s")}\n";
			}
			if (elapsedTime >= 60)
			{
				time += $"{Mathf.FloorToInt(elapsedTime / 60)} minute{(elapsedTime < 120 ? "" : "s")}\n";
			}
			time += $"{elapsedTime % 60} seconds";

			m_timeCompletedText.text = m_timeCompletedPrefix + "\n" + time;
			Show();
		}
	}
}