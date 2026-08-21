using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class CustomizationView : View
	{
		[SerializeField] private ShikakuBoard m_shikakuBoard;
		[SerializeField] private Slider m_sizeSlider;
		[SerializeField] private Slider m_maxAreaSlider;
		[SerializeField] private Toggle m_randomSeedToggle;

		private void Awake()
		{
			m_sizeSlider.onValueChanged.AddListener(UpdateSize);
			m_maxAreaSlider.onValueChanged.AddListener(UpdateMaxArea);
			m_randomSeedToggle.onValueChanged.AddListener(UpdateRandomSeed);
		}

		private void Start()
		{
			m_sizeSlider.value = m_shikakuBoard.Height;
			m_randomSeedToggle.isOn = m_shikakuBoard.UseRandomSeed;
			m_maxAreaSlider.value = m_shikakuBoard.MaxArea;
		}

		private void OnDestroy()
		{
			m_sizeSlider.onValueChanged.RemoveListener(UpdateSize);
			m_randomSeedToggle.onValueChanged.RemoveListener(UpdateRandomSeed);
		}

		private void UpdateSize(float newSize)
		{
			int size = Mathf.FloorToInt(newSize);
			m_shikakuBoard.Height = size;
			m_shikakuBoard.Width = size;
		}

		private void UpdateMaxArea(float newMaxArea)
		{
			m_shikakuBoard.MaxArea = (int)newMaxArea;
		}

		private void UpdateRandomSeed(bool isToggled)
		{
			m_shikakuBoard.UseRandomSeed = isToggled;
		}
	}
}