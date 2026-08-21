using UI;
using Unity.Properties;
using UnityEngine;

public class ShikakuSound : MonoBehaviour
{
	[SerializeField] private ShikakuCellsUI m_shikakuCells;
	[SerializeField] private AudioSource m_highlightStart;
	[SerializeField] private AudioSource m_highlightCorrect;
	[SerializeField] private AudioSource m_highlightIncorrect;

	private float m_volume;

	private void Awake()
	{
		// m_shikakuCells.OnHighlightStarted += () => m_highlightStart.Play();
		m_shikakuCells.OnHighlightCorrect += () => m_highlightCorrect.Play();
		m_shikakuCells.OnHighlightIncorrect += () => m_highlightIncorrect.Play();
	}

	public void ChangeVolumeTo(float volume)
	{
		m_volume = volume;
		m_highlightStart.volume = m_volume;
		m_highlightCorrect.volume = m_volume;
		m_highlightIncorrect.volume = m_volume;
	}
}