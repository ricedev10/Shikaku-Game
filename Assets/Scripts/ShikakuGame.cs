using System.Collections.Generic;
using UnityEngine;

// Holds the player's rectangles and knows how to validate them.
public class ShikakuGame
{
	public readonly ShikakuPuzzle Puzzle;
	public readonly List<RectInt> PlayerRegions = new List<RectInt>();

	public ShikakuGame(ShikakuPuzzle puzzle) { Puzzle = puzzle; }

	// Drawing a new rectangle wipes any it overlaps, then takes their place.
	public void AddRegion(RectInt r)
	{
		PlayerRegions.RemoveAll(existing => Overlaps(existing, r));
		PlayerRegions.Add(r);
	}

	public bool RemoveRegionAt(Vector2Int cell)
	{
		int i = PlayerRegions.FindIndex(r => r.Contains(cell));
		if (i < 0) return false;
		PlayerRegions.RemoveAt(i);
		return true;
	}

	// How a single region measures up on its own:
	//  +1 = correct (one clue, area matches), 0 = no clue inside yet, -1 = wrong.
	public int RegionStatus(RectInt r)
	{
		int clues = 0, value = 0;
		// foreach (var c in Puzzle.Clues)
		// 	if (r.Contains(c.Cell)) { clues++; value = c.Value; }

		// if (clues == 0) return 0;
		// if (clues == 1 && r.width * r.height == value) return 1;
		return -1;
	}

	// Fully solved = every region is correct, no overlaps, and no empty cells.
	public bool IsSolved()
	{
		var covered = new bool[Puzzle.Width, Puzzle.Height];
		foreach (var r in PlayerRegions)
		{
			if (RegionStatus(r) != 1) return false;
			for (int x = r.xMin; x < r.xMax; x++)
				for (int y = r.yMin; y < r.yMax; y++)
				{
					if (covered[x, y]) return false; // overlap
					covered[x, y] = true;
				}
		}
		for (int x = 0; x < Puzzle.Width; x++)
			for (int y = 0; y < Puzzle.Height; y++)
				if (!covered[x, y]) return false; // gap
		return true;
	}

	static bool Overlaps(RectInt a, RectInt b) =>
		a.xMin < b.xMax && a.xMax > b.xMin && a.yMin < b.yMax && a.yMax > b.yMin;
}