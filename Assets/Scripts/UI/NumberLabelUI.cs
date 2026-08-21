using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class NumberLabelUI : MonoBehaviour
	{
		[SerializeField] private Slider m_slider;
		private TextMeshProUGUI m_text;

		private void Awake()
		{
			m_text = GetComponent<TextMeshProUGUI>();

			m_slider.onValueChanged.AddListener(UpdateText);
			UpdateText(m_slider.value);
		}

		private void OnDestroy()
		{
			m_slider.onValueChanged.RemoveListener(UpdateText);
		}

		public void UpdateText(float number)
		{
			m_text.text = number.ToString();
		}
	}
}