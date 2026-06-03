using UnityEngine;

/// <summary>
/// UI视口缩放器 - 可附加到任何弹窗/UI根节点，基于屏幕分辨率自动缩放。
/// 
/// 工作原理：
/// - 根据参考分辨率（默认1080p）与当前屏幕高度计算缩放比例。
/// - 在Awake/Start时自动调整 GameObjects 的本地缩放和 BoxCollider 尺寸。
/// - 当 transform.localScale 已有设计缩放时，m_designScale 应设为该值。
/// 
/// 用法：
/// 1. 在 Unity Editor 中将此脚本附加到弹窗的根 GameObject。
/// 2. 在 Inspector 中调整 m_referenceHeight 和 m_minScale/m_maxScale。
/// </summary>
public class UIViewportScaler : MonoBehaviour
{
	[Header("参考分辨率")]
	[SerializeField]
	[Tooltip("参考高度（像素），默认1080p。当前屏幕高度/参考高度 = 缩放因子")]
	private float m_referenceHeight = 1080f;

	[Header("缩放限制")]
	[SerializeField]
	[Tooltip("最小缩放值，防止在极高分辨率下过小")]
	private float m_minScale = 1f;

	[SerializeField]
	[Tooltip("最大缩放值，防止在极低分辨率下过大")]
	private float m_maxScale = 2f;

	[Header("选项")]
	[SerializeField]
	[Tooltip("勾选后同时缩放子物体的 BoxCollider，确保点击区域匹配")]
	private bool m_scaleColliders = true;

	[SerializeField]
	[Tooltip("勾选后同时缩放 TextMesh 的字号")]
	private bool m_scaleTextMesh = false;

	[SerializeField]
	[Tooltip("仅非桌面平台生效")]
	private bool m_mobileOnly = true;

	private Vector3 m_originalScale = Vector3.one;

	private void Awake()
	{
		if (m_mobileOnly && DeviceInfo.ActiveDeviceFamily == DeviceInfo.DeviceFamily.Pc)
		{
			return;
		}

		m_originalScale = base.transform.localScale;
		ApplyScale();
	}

	/// <summary>
	/// 计算视口缩放因子。
	/// 公式：屏幕高度 / 参考高度，然后钳制到 [minScale, maxScale]。
	/// </summary>
	public float CalculateScaleFactor()
	{
		if (m_referenceHeight <= 0f)
		{
			return 1f;
		}
		float num = (float)Screen.height / m_referenceHeight;
		num = Mathf.Clamp(num, m_minScale, m_maxScale);
		return num;
	}

	private void ApplyScale()
	{
		float num = CalculateScaleFactor();
		if (Mathf.Approximately(num, 1f))
		{
			return;
		}

		// 缩放自身 transform
		base.transform.localScale = m_originalScale * num;

		// 可选：缩放 BoxCollider
		if (m_scaleColliders)
		{
			ScaleColliders(num);
		}

		// 可选：缩放 TextMesh 字号
		if (m_scaleTextMesh)
		{
			ScaleTextMeshes(num);
		}
	}

	private void ScaleColliders(float factor)
	{
		BoxCollider[] componentsInChildren = base.GetComponentsInChildren<BoxCollider>(true);
		foreach (BoxCollider boxCollider in componentsInChildren)
		{
			boxCollider.size *= factor;
		}
	}

	private void ScaleTextMeshes(float factor)
	{
		TextMesh[] componentsInChildren = base.GetComponentsInChildren<TextMesh>(true);
		foreach (TextMesh textMesh in componentsInChildren)
		{
			textMesh.characterSize *= factor;
			textMesh.fontSize = Mathf.RoundToInt((float)textMesh.fontSize * factor);
		}
	}
}
