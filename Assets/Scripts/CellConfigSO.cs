using System.IO;
using UnityEngine;

[CreateAssetMenu(fileName = "CellConfigSO", menuName = "Cell Config")]
public class CellConfigSO : ScriptableObject
{
	public Color HighlightColor;
	public Color[] SelectedColors;
	public Color DefaultColor;
	public Color IncorrectTextColor;
	public Color DefaultTextColor;
}