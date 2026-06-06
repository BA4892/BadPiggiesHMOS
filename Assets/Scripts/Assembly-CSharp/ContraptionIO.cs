using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public class ContraptionIO : WPFMonoBehaviour
{
 private void OnGUI()
 {
  if (WPFMonoBehaviour.levelManager == null || WPFMonoBehaviour.levelManager.gameState != LevelManager.GameState.Building)
  {
   if (this.m_panelOpen)
   {
    this.BlockGameInput(false);
   }
   this.m_panelOpen = false;
   return;
  }

  if (!this.m_skinInitialized)
  {
   // 防止其他组件（如 CheatsUtility）将 GUI.skin 设为 null 导致空引用
   this.m_skin = GUI.skin;
   if (this.m_skin == null)
   {
    this.m_skin = new GUISkin();
    GUI.skin = this.m_skin;
   }
   float dpi = Screen.dpi;
   // DPI 缩放因子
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
   this.m_skin.textField.fontSize = fontSize;
   this.m_skin.box.fontSize = fontSize;
   this.m_skin.button.wordWrap = true;
   this.m_skin.box.wordWrap = true;
   this.m_skinInitialized = true;
  }

		if (!this.m_panelOpen)
		{
			float btnSize = 60f * this.m_guiScale;
			float margin = 10f * this.m_guiScale;
			float cx = Screen.width - btnSize - margin;
			float cy = (Screen.height - btnSize * 2f - margin) / 2f;
			if (GUI.Button(new Rect(cx, cy, btnSize, btnSize), "载具"))
			{
				this.m_panelOpen = true;
				this.m_panelMode = PanelMode.Main;
				this.BlockGameInput(true);
			}
			if (GUI.Button(new Rect(cx, cy + btnSize + margin, btnSize, btnSize), "建造"))
			{
				this.m_panelOpen = true;
				this.m_panelMode = PanelMode.Build;
				this.BlockGameInput(true);
			}
		}
		else
		{
			this.DrawPanel();
		}
	}

	private void DrawPanel()
	{
		float panelW = 340f * this.m_guiScale;
		float panelH = 0f;

		switch (this.m_panelMode)
		{
			case PanelMode.Main:
				panelH = 200f * this.m_guiScale;
				break;
			case PanelMode.Build:
				panelH = 250f * this.m_guiScale;
				break;
			case PanelMode.Save:
				panelH = 260f * this.m_guiScale;
				break;
			case PanelMode.Load:
				panelH = 420f * this.m_guiScale;
				break;
			case PanelMode.ConfirmDelete:
				panelH = 160f * this.m_guiScale;
				break;
		}

		float px = (Screen.width - panelW) / 2f;
		float py = (Screen.height - panelH) / 2f;

		GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), "");
		string boxTitle = (this.m_panelMode == PanelMode.Build) ? "建造选项" : "载具管理";
		GUI.Box(new Rect(px, py, panelW, panelH), boxTitle);

		switch (this.m_panelMode)
		{
			case PanelMode.Main:
				DrawMainButtons(px, py, panelW);
				break;
			case PanelMode.Build:
				DrawBuildPanel(px, py, panelW);
				break;
			case PanelMode.Save:
				DrawSavePanel(px, py, panelW);
				break;
			case PanelMode.Load:
				DrawLoadPanel(px, py, panelW, panelH);
				break;
			case PanelMode.ConfirmDelete:
				DrawConfirmDelete(px, py, panelW);
				break;
		}
	}

	private void DrawMainButtons(float px, float py, float panelW)
	{
		float s = this.m_guiScale;
		float cy = py + 35f * s;
		float bw = panelW - 20f * s;
		float bh = 40f * s;

		if (GUI.Button(new Rect(px + 10f * s, cy, bw, bh), "保存载具"))
		{
			this.m_fileName = "contraption_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
			this.m_panelMode = PanelMode.Save;
		}
		cy += bh + 10f * s;

		if (GUI.Button(new Rect(px + 10f * s, cy, bw, bh), "载入载具"))
		{
			RefreshFileList();
			this.m_panelMode = PanelMode.Load;
		}
		cy += bh + 10f * s;

		if (GUI.Button(new Rect(px + 10f * s, cy, bw, bh), "关闭"))
		{
			this.m_panelOpen = false;
			this.BlockGameInput(false);
		}
	}

	private void DrawBuildPanel(float px, float py, float panelW)
	{
		float s = this.m_guiScale;
		float bw = panelW - 20f * s;
		float bh = 40f * s;
		float cy = py + 35f * s;

		string infiniteLabel = ConstructionUI.InfinitePartsEnabled ? "无限零件: 开" : "无限零件: 关";
		if (GUI.Button(new Rect(px + 10f * s, cy, bw, bh), infiniteLabel))
		{
			ConstructionUI.SetInfiniteParts(!ConstructionUI.InfinitePartsEnabled);
		}
		cy += bh + 10f * s;

		string freeGridLabel = ConstructionUI.FreeGridEnabled ? "自由建造: 开" : "自由建造: 关";
		if (GUI.Button(new Rect(px + 10f * s, cy, bw, bh), freeGridLabel))
		{
			ConstructionUI.SetFreeBuild(!ConstructionUI.FreeGridEnabled);
		}
		cy += bh + 10f * s;

		string overlapLabel = ConstructionUI.OverlapEnabled ? "重叠建造: 开" : "重叠建造: 关";
		if (GUI.Button(new Rect(px + 10f * s, cy, bw, bh), overlapLabel))
		{
			ConstructionUI.OverlapEnabled = !ConstructionUI.OverlapEnabled;
			PlayerPrefs.SetInt("ConstructionUI_Overlap", ConstructionUI.OverlapEnabled ? 1 : 0);
		}
		cy += bh + 10f * s;

		if (GUI.Button(new Rect(px + 10f * s, cy, bw, bh), "关闭"))
		{
			this.m_panelOpen = false;
			this.BlockGameInput(false);
		}
	}

	private void DrawSavePanel(float px, float py, float panelW)
	{
		float s = this.m_guiScale;
		float bw = panelW - 20f * s;
		float bh = 40f * s;

		if (GUI.Button(new Rect(px + 10f * s, py + 30f * s, 60f * s, 30f * s), "返回"))
		{
			this.m_panelMode = PanelMode.Main;
			return;
		}

		GUI.Label(new Rect(px + 10f * s, py + 75f * s, bw, 25f * s), "文件名:");

		GUI.SetNextControlName("SaveFileName");
		this.m_fileName = GUI.TextField(new Rect(px + 10f * s, py + 100f * s, bw, 30f * s), this.m_fileName);

		if (GUI.Button(new Rect(px + 10f * s, py + 145f * s, bw, bh), "💾  保存"))
		{
			string safeName = SanitizeFileName(this.m_fileName);
			if (string.IsNullOrEmpty(safeName))
			{
				safeName = "unnamed";
			}
			SaveContraption(safeName);
			this.m_panelMode = PanelMode.Main;
		}

		if (GUI.Button(new Rect(px + 10f * s, py + 195f * s, bw, bh), "取消"))
		{
			this.m_panelMode = PanelMode.Main;
		}
	}

	private void DrawLoadPanel(float px, float py, float panelW, float panelH)
	{
		float s = this.m_guiScale;
		float bw = panelW - 20f * s;

		if (GUI.Button(new Rect(px + 10f * s, py + 30f * s, 60f * s, 30f * s), "返回"))
		{
			this.m_panelMode = PanelMode.Main;
			return;
		}

		GUI.Label(new Rect(px + 75f * s, py + 33f * s, bw - 85f * s, 30f * s), "点击文件名载入，点击×删除");

		float listY = py + 65f * s;
		float listH = panelH - 75f * s;

		if (this.m_fileList.Count == 0)
		{
			GUI.Label(new Rect(px + 10f * s, listY, bw, 40f * s), "暂无已保存的载具");
			return;
		}

		this.m_scrollPos = GUI.BeginScrollView(
			new Rect(px + 10f * s, listY, bw, listH),
			this.m_scrollPos,
			new Rect(0f, 0f, bw - 20f * s, this.m_fileList.Count * 50f * s));

		float iy = 0f;
		foreach (string filePath in this.m_fileList)
		{
			string fileName = Path.GetFileNameWithoutExtension(filePath);

			if (GUI.Button(new Rect(0f, iy, bw - 55f * s, 45f * s), fileName))
			{
				LoadContraption(filePath);
				this.m_panelOpen = false;
				this.BlockGameInput(false);
			}

			if (GUI.Button(new Rect(bw - 50f * s, iy + 5f * s, 40f * s, 35f * s), "×"))
			{
				this.m_deleteTarget = filePath;
				this.m_panelMode = PanelMode.ConfirmDelete;
			}

			iy += 50f * s;
		}

		GUI.EndScrollView();
	}

	private void DrawConfirmDelete(float px, float py, float panelW)
	{
		float s = this.m_guiScale;
		float bw = panelW - 20f * s;
		float bh = 40f * s;

		string fileName = Path.GetFileNameWithoutExtension(this.m_deleteTarget);
		GUI.Label(new Rect(px + 10f * s, py + 40f * s, bw, 30f * s), "确认删除 \"" + fileName + "\"？");

		if (GUI.Button(new Rect(px + 10f * s, py + 80f * s, bw, bh), "确认删除"))
		{
			try
			{
				File.Delete(this.m_deleteTarget);
				Debug.Log("已删除: " + fileName);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("删除失败: " + ex.Message);
			}
			this.m_deleteTarget = null;
			RefreshFileList();
			this.m_panelMode = PanelMode.Load;
		}

		if (GUI.Button(new Rect(px + 10f * s, py + 130f * s, bw, bh), "取消"))
		{
			this.m_deleteTarget = null;
			this.m_panelMode = PanelMode.Load;
		}
	}

	private void RefreshFileList()
	{
		this.m_fileList.Clear();
		string dir = Application.persistentDataPath + "/contraption_exports";
		if (Directory.Exists(dir))
		{
			string[] files = Directory.GetFiles(dir, "*.xml");
			Array.Sort(files);
			Array.Reverse(files);
			this.m_fileList.AddRange(files);
		}
	}

	private void SaveContraption(string safeName)
	{
		Contraption contraption = WPFMonoBehaviour.levelManager.ContraptionProto;
		if (contraption.Parts.Count == 0)
		{
			Debug.LogWarning("当前没有零件，无法保存空载具");
			return;
		}
		ContraptionDataset dataset = new ContraptionDataset();
		foreach (BasePart part in contraption.Parts)
		{
			dataset.AddPart(part.m_coordX, part.m_coordY, (int)part.m_partType, part.customPartIndex, part.m_gridRotation, part.m_flipped);
		}
		dataset.freeGridEnabled = ConstructionUI.FreeGridEnabled;
		dataset.overlapEnabled = ConstructionUI.OverlapEnabled;
		dataset.infinitePartsEnabled = ConstructionUI.InfinitePartsEnabled;

		string dir = Application.persistentDataPath + "/contraption_exports";
		Directory.CreateDirectory(dir);
		string path = dir + "/" + safeName + ".xml";

		XmlSerializer xs = new XmlSerializer(typeof(ContraptionDataset));
		using (StreamWriter sw = new StreamWriter(path))
		{
			xs.Serialize(sw, dataset);
		}

		Debug.Log("载具已保存到: " + path);
	}

	private void LoadContraption(string filePath)
	{
		if (!File.Exists(filePath))
		{
			Debug.LogWarning("文件不存在: " + filePath);
			return;
		}

		XmlSerializer xs = new XmlSerializer(typeof(ContraptionDataset));
		ContraptionDataset loaded;
		using (StreamReader sr = new StreamReader(filePath))
		{
			loaded = (xs.Deserialize(sr) as ContraptionDataset);
		}

		if (loaded == null || loaded.ContraptionDatasetList.Count == 0)
		{
			Debug.LogWarning("载具文件无效或为空: " + filePath);
			return;
		}

		WPFMonoBehaviour.levelManager.ConstructionUI.ClearContraption();

		if (loaded.freeGridEnabled)
		{
			ConstructionUI.SetFreeBuild(true);
		}
		if (loaded.infinitePartsEnabled)
		{
			ConstructionUI.SetInfiniteParts(true);
		}
		if (loaded.overlapEnabled)
		{
			ConstructionUI.OverlapEnabled = true;
		}

		foreach (ContraptionDataset.ContraptionDatasetUnit unit in loaded.ContraptionDatasetList)
		{
			BasePart.PartType pt = (BasePart.PartType)unit.partType;
			ConstructionUI.PartDesc pd = WPFMonoBehaviour.levelManager.ConstructionUI.FindPartDesc(pt);
			if (pd != null)
			{
				ConstructionUI ui = WPFMonoBehaviour.levelManager.ConstructionUI;
				BasePart placed = ui.SetPartAt(unit.x, unit.y, pd.part, true);
				if (placed != null)
				{
					placed.SetRotation((BasePart.GridRotation)unit.rot);
					placed.SetFlipped(unit.flipped);
					if (unit.customPartIndex > 0)
					{
						placed.customPartIndex = unit.customPartIndex;
					}
				}
			}
		}

		Debug.Log("已载入: " + Path.GetFileName(filePath));
	}

	private void BlockGameInput(bool block)
	{
		ConstructionUI.BlockInput = block;
	}

	/// <summary>打开建造选项面板（供外部按钮调用）</summary>
	public void OpenBuildPanel()
	{
		this.m_panelOpen = true;
		this.m_panelMode = PanelMode.Build;
		this.BlockGameInput(true);
	}

	/// <summary>
	/// 判断屏幕坐标是否点击在 ContraptionIO 的按钮区域上，
	/// 用于 ConstructionUI.HandleDragging 在 Update 阶段提前屏蔽网格交互。
	/// </summary>
	public static bool IsPointerOverButton(Vector2 screenPos)
	{
		// 调用方在 OnGUI 外无法获取实例 m_guiScale，用估算值
		// 按钮至少 60px + margin 10px，猜测 m_guiScale 最小值 1.0
		float btnSize = 60f;
		float margin = 10f;
		float cx = (float)Screen.width - btnSize - margin;
		float cy = ((float)Screen.height - btnSize * 2f - margin) / 2f;
		Rect vehicleBtn = new Rect(cx, cy, btnSize, btnSize);
		Rect buildBtn = new Rect(cx, cy + btnSize + margin, btnSize, btnSize);
		return vehicleBtn.Contains(screenPos) || buildBtn.Contains(screenPos);
	}

	private static string SanitizeFileName(string name)
	{
		if (string.IsNullOrEmpty(name)) return "";
		char[] invalid = Path.GetInvalidFileNameChars();
		foreach (char c in invalid)
		{
			name = name.Replace(c.ToString(), "_");
		}
		return name.Trim();
	}

	private enum PanelMode
	{
		Main,
		Build,
		Save,
		Load,
		ConfirmDelete
	}

	private GUISkin m_skin;
	private bool m_skinInitialized;
	private float m_guiScale = 1f;
	private bool m_panelOpen;
	private PanelMode m_panelMode;
	private string m_fileName = "";
	private string m_deleteTarget;
	private Vector2 m_scrollPos;
	private List<string> m_fileList = new List<string>();
}
