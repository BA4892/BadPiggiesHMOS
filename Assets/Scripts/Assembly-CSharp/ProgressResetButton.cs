using UnityEngine;

public class ProgressResetButton : MonoBehaviour
{
	private GUISkin m_skin;
	private float m_guiScale = 1f;
	private bool m_skinInitialized;

	private void OnGUI()
	{
		if (Singleton<BuildCustomizationLoader>.Instance.CheatsEnabled || Singleton<BuildCustomizationLoader>.Instance.LessCheats)
		{
			if (!this.m_skinInitialized)
			{
				this.m_skin = GUI.skin;
				float dpi = Screen.dpi;
				if (dpi > 1f)
				{
					this.m_guiScale = dpi / 160f;
				}
				else
				{
					this.m_guiScale = (float)Screen.height / 1080f;
				}
				this.m_guiScale = Mathf.Clamp(this.m_guiScale, 1f, 3.5f);

				int fontSize;
				if (dpi > 1f)
				{
					fontSize = Mathf.FloorToInt(0.1f * dpi + 2f);
				}
				else
				{
					fontSize = Mathf.RoundToInt(13f * (float)Screen.height / 1080f);
				}
				fontSize = Mathf.Max(fontSize, 13);
				this.m_skin.button.fontSize = fontSize;
				this.m_skin.label.fontSize = fontSize;
				this.m_skinInitialized = true;
			}
			float s = this.m_guiScale;
			if (GUI.Button(new Rect(10f * s, ((float)Screen.height - 50f * s) * 0.5f, 100f * s, 50f * s), "选项"))
			{
				Singleton<GameManager>.Instance.LoadCheatsPanel();
			}
		}
	}
}
