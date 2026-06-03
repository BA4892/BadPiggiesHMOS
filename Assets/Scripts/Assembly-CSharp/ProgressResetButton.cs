using UnityEngine;

public class ProgressResetButton : MonoBehaviour
{
	private void OnGUI()
	{
		if (Singleton<BuildCustomizationLoader>.Instance.CheatsEnabled || Singleton<BuildCustomizationLoader>.Instance.LessCheats)
		{
			if (GUI.Button(new Rect(10f, ((float)Screen.height - 50f) * 0.5f, 100f, 50f), "选项"))
			{
				Singleton<GameManager>.Instance.LoadCheatsPanel();
			}
		}
	}
}
