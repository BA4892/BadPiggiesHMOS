using UnityEngine;
using UnityEngine.UI;

public class GUITextureAspectFix : MonoBehaviour
{
	public void Awake()
	{
		this.m_origSize = GetComponent<RectTransform>().sizeDelta;
		this.FixAspect();
	}

	public void LateUpdate()
	{
		this.FixAspect();
	}

	private void FixAspect()
	{
		RawImage component = base.GetComponent<RawImage>();
		if (component == null || component.texture == null)
		{
			return;
		}
		Vector2 origSize = this.m_origSize;
		float num = (float)Screen.width / (float)Screen.height;
		float num2 = (float)component.texture.width / (float)component.texture.height;
		origSize.y *= num / num2;
		GetComponent<RectTransform>().sizeDelta = origSize;
	}

	protected Vector2 m_origSize;
}
