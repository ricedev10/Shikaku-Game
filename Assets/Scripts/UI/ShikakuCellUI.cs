using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UI
{
	[RequireComponent(typeof(GridLayoutGroup), typeof(GraphicRaycaster))]
	public class ShikakuCellsUI : View
	{
		public event UnityAction OnHighlightStarted;
		public event UnityAction OnHighlightCorrect;
		public event UnityAction OnHighlightIncorrect;

		[SerializeField] private ShikakuInput m_shikakuInput;
		[SerializeField] private ShikakuBoard m_shikakuBoard;
		[SerializeField] private Transform m_cellPrefab;
		[SerializeField] private View m_loadingView;

		private GridLayoutGroup m_gridLayoutGroup;
		private GraphicRaycaster m_graphicRaycaster;
		private List<CellUI> m_cells = new List<CellUI>();
		private RectIntList m_selectedRects = new RectIntList();
		private bool m_isSelecting = false;
		private Vector2Int m_hoverPosition;
		private Vector2Int m_startRegion;

		private void Awake()
		{
			Debug.Assert(
				m_cellPrefab.GetComponent<CellUI>(),
				"Cell Prefab must have a CellUI component");

			m_gridLayoutGroup = GetComponent<GridLayoutGroup>();
			m_graphicRaycaster = GetComponent<GraphicRaycaster>();

			m_shikakuInput.OnHighlightStart += OnHighlightStart;
			m_shikakuInput.OnHighlightEnd += OnHighlightEnd;
			m_shikakuBoard.OnPuzzleGenerated += OnPuzzleGenerated;
			m_gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
		}

		private void Update()
		{
			if (m_shikakuInput.CanHighlight)
			{
				CellUI cellUI = FindHighlightedCell();
				if (cellUI)
				{
					m_hoverPosition = cellUI.GridPosition;
					UpdateCellVisual();
				}
			}

		}

		private void OnHighlightStart()
		{
			CellUI cellUI = FindHighlightedCell();
			if (cellUI)
			{
				m_startRegion = cellUI.GridPosition;
				m_isSelecting = true;
				OnHighlightStarted?.Invoke();
			}
		}

		private void OnHighlightEnd()
		{
			if (!m_isSelecting) return;

			AddSelectedRect();
			m_isSelecting = false;

			UpdateCellVisual();
		}

		private CellUI FindHighlightedCell()
		{
			Vector2 pointerPosition = m_shikakuInput.GetPointerPosition();
			PointerEventData pointerEventData = new PointerEventData(EventSystem.current)
			{
				position = pointerPosition
			};

			List<RaycastResult> hits = new List<RaycastResult>();
			m_graphicRaycaster.Raycast(pointerEventData, hits);

			if (hits.Count > 0)
			{
				CellUI cellUI = hits[0].gameObject.GetComponent<CellUI>();
				if (m_cells.Contains(cellUI))
				{
					return cellUI;
				}
			}

			return null;
		}

		private void UpdateCellVisual()
		{

			RectInt hoveringRect = GetHighlightedRect();

			for (int i = 0; i < m_cells.Count; i++)
			{
				CellUI cellUI = m_cells[i];
				Vector2Int position = GetPositionFromIndex(i);
				RectInt? selectedRect = m_selectedRects.FindFirstContains(position);
				if (m_isSelecting && hoveringRect.Contains(position))
				{
					cellUI.State = CellUI.CellState.Highlighted;
				}
				else if (selectedRect.HasValue)
				{
					ShikakuPuzzle.Clue? clue = m_shikakuBoard.ShikakuPuzzle.TryGetClueIn(selectedRect.Value);

					// Label incorrect/correct cell count
					if (clue.HasValue)
					{
						int area = selectedRect.Value.width * selectedRect.Value.height;
						cellUI.Seed = selectedRect.Value.GetHashCode();
						if (clue.Value.Area != area)
						{
							cellUI.State = CellUI.CellState.IncorrectSelected;
						}
						else
						{
							cellUI.State = CellUI.CellState.Selected;
						}
					}
				}
				else
				{
					cellUI.State = CellUI.CellState.Default;
				}
			}
		}

		private RectInt GetHighlightedRect()
		{
			int xMin = 0;
			if (m_hoverPosition.x < m_startRegion.x)
				xMin = m_hoverPosition.x;
			else
				xMin = m_startRegion.x;

			int yMin = 0;
			if (m_hoverPosition.y < m_startRegion.y)
				yMin = m_hoverPosition.y;
			else
				yMin = m_startRegion.y;

			int width = 1 + Mathf.Abs(m_hoverPosition.x - m_startRegion.x);
			int height = 1 + Mathf.Abs(m_hoverPosition.y - m_startRegion.y);

			return new RectInt(xMin, yMin, width, height);
		}

		// Only adds selected if no overlaps
		// Also checks if we have a solution after adding
		private void AddSelectedRect()
		{
			RectInt selectedRect = GetHighlightedRect();

			// Can only add if it contains a clue
			ShikakuPuzzle.Clue? clue = m_shikakuBoard.ShikakuPuzzle.TryGetClueIn(selectedRect);
			if (!clue.HasValue)
				return;
			else
			{
				if (clue.Value.Area == selectedRect.width * selectedRect.height)
				{
					OnHighlightCorrect?.Invoke();
				}
				else
				{
					OnHighlightIncorrect?.Invoke();
				}
			}

			// Remove the overlapping rects before adding rect
			if (m_selectedRects.Overlaps(selectedRect))
			{
				foreach (RectInt rectInt in m_selectedRects.GetOverlapRects(selectedRect))
				{
					m_selectedRects.Remove(rectInt);
				}
			}

			m_selectedRects.Add(selectedRect);
			SubmitSolution();
		}

		private void SubmitSolution()
		{
			m_shikakuBoard.SubmitSolution(m_selectedRects);
		}

		private async void OnPuzzleGenerated()
		{
			m_selectedRects.Clear();
			m_isSelecting = false;
			RefreshCells();

			m_loadingView.Hide();
			Show();
		}

		private void ClearCells()
		{
			foreach (CellUI cellUI in m_cells)
			{
				Destroy(cellUI.gameObject);
			}
			m_cells.Clear();
		}

		private void RefreshCells()
		{
			ClearCells();
			int newCells = m_shikakuBoard.Height * m_shikakuBoard.Width;

			// Add cells
			for (int i = 0; i < newCells; i++)
			{
				Transform cell = Instantiate(m_cellPrefab, transform);
				Vector2Int position = GetPositionFromIndex(i);

				CellUI cellUI = cell.GetComponent<CellUI>();
				cellUI.GridPosition = position;
				cell.name = $"Cell_{i}";
				cell.gameObject.SetActive(true);

				ShikakuPuzzle.Clue? clue = m_shikakuBoard.ShikakuPuzzle.TryGetClueAt(position);
				if (clue.HasValue)
					cellUI.ShowClue(clue.Value.Area);
				else
					cellUI.ShowCell();

				m_cells.Add(cellUI);
			}

			m_gridLayoutGroup.constraintCount = m_shikakuBoard.Width;
		}

		private Vector2Int GetPositionFromIndex(int index)
		{
			int x = index % m_shikakuBoard.Width;
			int y = index / m_shikakuBoard.Width;
			return new Vector2Int(x, y);
		}
	}
}