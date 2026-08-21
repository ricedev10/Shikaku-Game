using System.Collections.Generic;
using UnityEngine;

public class RectIntList : List<RectInt>
{
	public bool Contains(Vector2Int position)
	{
		return FindFirstContains(position).HasValue;
	}

	public bool Overlaps(RectInt rectInt)
	{
		return FindFirstSolutionOverlap(rectInt).HasValue;
	}

	public List<RectInt> GetOverlapRects(RectInt rectInt)
	{
		List<RectInt> overlapRects = new List<RectInt>();
		foreach (RectInt rectIntSolution in this)
		{
			if (rectInt.Overlaps(rectIntSolution))
			{
				overlapRects.Add(rectIntSolution);
			}
		}

		return overlapRects;
	}

	public RectInt? FindFirstSolutionOverlap(RectInt rectInt)
	{
		foreach (RectInt rectIntSolution in this)
		{
			if (rectIntSolution.Overlaps(rectInt))
			{
				return rectIntSolution;
			}
		}

		return null;
	}

	public RectInt? FindFirstContains(Vector2Int position)
	{
		foreach (RectInt rectInt in this)
		{
			if (rectInt.Contains(position))
			{
				return rectInt;
			}
		}

		return null;
	}
}