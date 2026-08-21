using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Contains the intended solution to a shikaku puzzle.
/// Create a new puzzle based on a seed with a given height/width
/// </summary>
public class ShikakuPuzzle
{
	public readonly int Height;
	public readonly int Width;
	public readonly int MaxArea;
	public readonly RectIntList Solution;
	public readonly List<Clue> Clues;

	public struct Clue
	{
		public Vector2Int Position;
		public int Area;
	}

	public ShikakuPuzzle(int height = 5, int width = 5, int maxArea = 3, int? seed = null)
	{
		System.Random rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
		Solution = BuildSolution(height, width, maxArea, rng);

		Clues = new List<Clue>();
		foreach (RectInt rectInt in Solution)
		{
			// Place a random clue in each rect
			Clues.Add(new Clue()
			{
				Position = new Vector2Int(
					rng.Next(rectInt.xMin, rectInt.xMax),
					rng.Next(rectInt.yMin, rectInt.yMax)),
				Area = rectInt.width * rectInt.height
			});
		}

		Height = height;
		Width = width;
	}

	public Clue? TryGetClueAt(Vector2Int position)
	{
		foreach (Clue clueSolution in Clues)
		{
			if (clueSolution.Position == position)
			{
				return clueSolution;
			}
		}

		return null;
	}

	public Clue? TryGetClueAt(int x, int y)
	{
		return TryGetClueAt(new Vector2Int(x, y));
	}

	public Clue? TryGetClueIn(RectInt rectInt)
	{
		foreach (Clue clue in Clues)
		{
			if (rectInt.Contains(clue.Position))
			{
				return clue;
			}
		}

		return null;
	}

	public bool IsSolution(List<RectInt> potentialSolution)
	{
		if (potentialSolution.Count != Solution.Count)
			return false;

		// A valid solution is the following:
		// 1. All rects have 1 unique clue contained
		// 2. All rects have the appropriate size
		// 3. All rects are within bounds
		List<Clue> searchedClues = new List<Clue>();
		foreach (RectInt rect in potentialSolution)
		{
			// 1. check for ONE clue
			Clue? oneClue = null;
			foreach (Clue clue in Clues)
			{
				if (rect.Contains(clue.Position))
				{
					if (!searchedClues.Contains(clue))
					{
						searchedClues.Add(clue);
						oneClue = clue;
					}
					else
					{
						Debug.Log($"Clue already found: {clue.Position}--{rect}");
						return false;
					}
				}
			}

			// 2. Check size
			if (oneClue.Value.Area != rect.width * rect.height)
			{
				Debug.Log("Area not exact");
				return false;
			}

			// 3. Check bounds
			if (rect.xMin < 0 || rect.yMin < 0)
			{
				Debug.Log("out of min bounds");
				return false;
			}
			if (rect.xMax > Width || rect.yMax > Height)
			{
				Debug.Log($"out of max bounds x:{rect.xMax} y:{rect.yMax}");
				Debug.Log($"Width{Width} Height{Height}");
				return false;
			}
		}

		// Finally, make sure all clues where used
		return searchedClues.Count == Clues.Count;
	}

	private static RectIntList BuildSolution(
		int height, int width, int maxArea,
		System.Random rng)
	{
		RectIntList solution = new RectIntList();
		Vector2Int? firstEmptyPosition = FindFirstEmpty(solution, height, width);
		while (firstEmptyPosition != null)
		{
			Vector2Int size = new Vector2Int(
					rng.Next(1, 1 + Mathf.Min(maxArea, width - firstEmptyPosition.Value.x)),
					rng.Next(1, 1 + Mathf.Min(maxArea, height - firstEmptyPosition.Value.y)));
			RectInt fill = new RectInt(
				firstEmptyPosition.Value,
				size
			);
			RectInt? overlap = solution.FindFirstSolutionOverlap(fill);
			while (overlap.HasValue)
			{
				if (overlap.Value.x > fill.x)
				{
					fill.width -= 1;
				}
				if (overlap.Value.y > fill.y)
				{
					fill.height -= 1;
				}
				overlap = solution.FindFirstSolutionOverlap(fill);
			}

			solution.Add(fill);
			firstEmptyPosition = FindFirstEmpty(solution, height, width);
		}

		return solution;
	}

	private static Vector2Int? FindFirstEmpty(List<RectInt> solution, int height, int width)
	{
		Vector2Int position = Vector2Int.zero;
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				position.x = x;
				position.y = y;
				if (!DoesContainCell(solution, position))
				{
					return position;
				}
			}
		}

		return null;
	}

	private static bool DoesContainCell(List<RectInt> solution, Vector2Int cellPosition)
	{
		foreach (RectInt rectInt in solution)
		{
			if (rectInt.Contains(cellPosition))
				return true;
		}

		return false;
	}
}