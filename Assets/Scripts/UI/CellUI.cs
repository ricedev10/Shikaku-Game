using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI
{
	[RequireComponent(typeof(Animator))]
	public class CellUI : MonoBehaviour
	{
		private const string k_isHovering = "IsHovering";

		public int Seed = 0; // For synchozing random selected colors
		public Vector2Int GridPosition;

		private CellState m_state;
		public CellState State
		{
			get => m_state; set
			{
				Random.InitState(Seed);
				int rand_i = Random.Range(0, m_cellConfigSO.SelectedColors.Length);

				switch (value)
				{
					case CellState.Highlighted:
						m_backgroundImage.color = m_cellConfigSO.HighlightColor;
						m_clueText.color = m_cellConfigSO.DefaultTextColor;
						m_animatorController.SetBool(k_isHovering, true);
						break;
					case CellState.Selected:
						Random.InitState(Seed);
						m_backgroundImage.color = m_cellConfigSO.SelectedColors[rand_i];
						m_clueText.color = m_cellConfigSO.DefaultTextColor;
						m_animatorController.SetBool(k_isHovering, false);
						break;
					case CellState.IncorrectSelected:
						m_backgroundImage.color = m_cellConfigSO.SelectedColors[rand_i];
						m_clueText.color = m_cellConfigSO.IncorrectTextColor;
						m_animatorController.SetBool(k_isHovering, false);
						break;
					default:
						m_backgroundImage.color = m_cellConfigSO.DefaultColor;
						m_clueText.color = m_cellConfigSO.DefaultTextColor;
						m_animatorController.SetBool(k_isHovering, false);
						break;
				}
				m_state = value;
			}
		}
		public enum CellState
		{
			Default,
			Selected,
			Highlighted,
			IncorrectSelected
		}

		[SerializeField] private CellConfigSO m_cellConfigSO;
		[SerializeField] private Image m_backgroundImage;
		[SerializeField] private TextMeshProUGUI m_clueText;

		private Animator m_animatorController;

		private void Awake()
		{
			m_animatorController = GetComponent<Animator>();
		}

		// Shows the cell as a clue or hint
		public void ShowClue(int clueNumber)
		{
			m_clueText.text = clueNumber.ToString();
		}

		// Shows a blank cell
		public void ShowCell()
		{
			m_clueText.text = "";
		}
	}
}