using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderToScale : MonoBehaviour
{
	[SerializeField] private Transform m_target;
	private Slider m_slider;

	private void Awake()
	{
		m_slider = GetComponent<Slider>();
		m_slider.onValueChanged.AddListener(UpdateScale);
	}

	private void UpdateScale(float scale)
	{
		m_target.localScale = Vector3.one * scale;
	}
}