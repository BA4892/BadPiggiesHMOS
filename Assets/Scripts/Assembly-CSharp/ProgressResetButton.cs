using UnityEngine;

public class ProgressResetButton : MonoBehaviour
{
	private void OnGUI()
	{
		if (Singleton<BuildCustomizationLoader>.Instance.CheatsEnabled || Singleton<BuildCustomizationLoader>.Instance.LessCheats)
		{
			GUILayout.BeginArea(new Rect(10f, 0f, (float)Screen.width * 0.3f, (float)Screen.height));
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("选项"))
			{
				Singleton<GameManager>.Instance.LoadCheatsPanel();
			}
			GUILayout.FlexibleSpace();
			GUILayout.EndArea();
		}
	}
}
