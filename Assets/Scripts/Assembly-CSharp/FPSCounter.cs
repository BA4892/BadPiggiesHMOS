using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class FPSCounter : MonoBehaviour
{
	private void Awake()
	{
		base.enabled = true;
		if (base.enabled)
		{
			// Create a Canvas for the FPS text (required by UI.Text in Unity 2022+)
			GameObject canvasObj = new GameObject("FPSCanvas");
			Canvas canvas = canvasObj.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 9999;
			canvasObj.AddComponent<CanvasScaler>();
			canvasObj.AddComponent<GraphicRaycaster>();
			UnityEngine.Object.DontDestroyOnLoad(canvasObj);

			// Create the Text component
			GameObject textObj = new GameObject("FPSText");
			textObj.transform.SetParent(canvasObj.transform, false);
			m_fps = textObj.AddComponent<Text>();
			m_fps.fontSize = 13;
			m_fps.alignment = TextAnchor.LowerLeft;
			m_fps.color = Color.white;

			// Position at lower-left corner
			RectTransform rt = m_fps.rectTransform;
			rt.anchorMin = new Vector2(0f, 0f);
			rt.anchorMax = new Vector2(0f, 0f);
			rt.pivot = new Vector2(0f, 0f);
			rt.anchoredPosition = new Vector2(10f, 10f);
			rt.sizeDelta = new Vector2(300f, 50f);

			UnityEngine.Object.DontDestroyOnLoad(this);
			m_stopwatch.Start();
		}
	}

	private void Update()
	{
		this.timeleft -= Time.deltaTime;
		this.frames += 1f;
		if (this.timeleft <= 0f)
		{
			float num = (float)this.m_stopwatch.ElapsedMilliseconds / 1000f;
			float num2 = this.frames / num;
			this.m_fps.text = num2.ToString("f2");
			this.timeleft = this.updateInterval;
			this.frames = 0f;
			this.m_stopwatch.Reset();
			this.m_stopwatch.Start();
		}
	}

	private Text m_fps;

	private float updateInterval = 0.5f;

	private float frames;

	private float timeleft;

	private Stopwatch m_stopwatch = new Stopwatch();
}
