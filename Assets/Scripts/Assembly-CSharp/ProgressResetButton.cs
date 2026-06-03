using UnityEngine;

public class ProgressResetButton : MonoBehaviour
{
	private void OnGUI()
	{
		if (Singleton<BuildCustomizationLoader>.Instance.CheatsEnabled || Singleton<BuildCustomizationLoader>.Instance.LessCheats)
		{
			GUILayout.BeginArea(new Rect(10f, 0f, 80f, (float)Screen.height));
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("选项", GUILayout.ExpandWidth(false)))
			{
				Singleton<GameManager>.Instance.LoadCheatsPanel();
			}
			GUILayout.FlexibleSpace();
			GUILayout.EndArea();
		}
	}
}
