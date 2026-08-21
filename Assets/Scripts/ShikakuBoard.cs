using UI;
using UnityEngine;
using UnityEngine.Events;

// Attach to ONE empty GameObject in an empty scene and press Play.
// It builds the camera, grid, clue numbers and region overlays entirely in code,
// so there is nothing to wire up in the Inspector.
//
// Controls: click-drag to draw a rectangle. Click a single cell of an existing
// region to delete it. Green = region matches its clue, red = wrong, blue = no
// clue inside yet.
[RequireComponent(typeof(CanvasGroup))]
public class ShikakuBoard : View
{
	public event UnityAction OnPuzzleGenerated;
	public UnityEvent OnPuzzleLoading;
	public UnityEvent OnPuzzleCompleted;

	[SerializeField] private AchievementsSO m_achievementsSO;

	[Header("Puzzle")]
	public int Width = 7;
	public int Height = 7;
	public int MaxArea = 9; // largest region the generator will make
	public bool UseRandomSeed = true; // set to false to use "Seed"
	public int Seed = 0;

	[Header("Style")]
	[SerializeField] private float Padding = 0.1f;

	public ShikakuPuzzle ShikakuPuzzle { get => m_shikakuPuzzle; }
	private ShikakuPuzzle m_shikakuPuzzle;

	private CanvasGroup m_canvasGroup;
	[SerializeField] private GameObject[] m_gameObjectsToHide;

	private double m_timeStarted;
	private double m_timeEnded;

	private void Awake()
	{
		m_canvasGroup = GetComponent<CanvasGroup>();
	}

	private void Start()
	{
		GeneratePuzzleAsync();
	}

	public async void GeneratePuzzleAsync()
	{
		OnPuzzleLoading?.Invoke();

		m_shikakuPuzzle = await LoadPuzzle();
		m_timeStarted = Time.timeAsDouble;
		OnPuzzleGenerated?.Invoke();
	}

	private async Awaitable<ShikakuPuzzle> LoadPuzzle()
	{
#if !UNITY_WEBGL || UNITY_EDITOR
		await Awaitable.BackgroundThreadAsync();
#endif

		ShikakuPuzzle shikakuPuzzle = new ShikakuPuzzle(
			Height, Width, MaxArea, UseRandomSeed ? null : Seed
		);

#if !UNITY_WEBGL || UNITY_EDITOR
		await Awaitable.MainThreadAsync();
#endif
		return shikakuPuzzle;
	}

	public void SubmitSolution(RectIntList solution)
	{
		if (m_shikakuPuzzle.IsSolution(solution))
		{
			m_timeEnded = Time.timeAsDouble;
			OnPuzzleCompleted?.Invoke();

			AchievementsSO.AchievementStats stats = m_achievementsSO.Stats;
			stats.PuzzlesCompleted += 1;

			if (GetTimePlayed() < stats.FastestTime || stats.FastestTime <= 0)
			{
				stats.FastestTime = GetTimePlayed();
			}

			m_achievementsSO.UpdateAchievements(stats);

			Debug.Log("Completed puzzle!");
		}
	}

	public float GetTimePlayed()
	{
		return (float)(m_timeEnded - m_timeStarted);
	}

	public new void Hide()
	{
		m_canvasGroup.alpha = 0.5f;
		foreach (GameObject gameObject in m_gameObjectsToHide)
		{
			gameObject.SetActive(false);
		}
	}

	public new void Show()
	{
		m_canvasGroup.alpha = 1f;
		foreach (GameObject gameObject in m_gameObjectsToHide)
		{
			gameObject.SetActive(true);
		}
	}
}