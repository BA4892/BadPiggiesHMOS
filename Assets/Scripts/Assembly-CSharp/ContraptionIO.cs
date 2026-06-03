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
			this.m_panelOpen = false;
			return;
		}

		if (!this.m_skinInitialized)
		{
			this.m_skin = GUI.skin;
			float dpi = Screen.dpi;
			int fontSize = (dpi > 1f) ? Mathf.FloorToInt(0.1f * dpi + 2f) : 13;
			this.m_skin.button.fontSize = fontSize;
			this.m_skin.label.fontSize = fontSize;
			this.m_skin.textField.fontSize = fontSize;
			this.m_skin.button.wordWrap = true;
			this.m_skinInitialized = true;
		}

		if (!this.m_panelOpen)
		{
			float btnSize = Mathf.Min(Screen.width, Screen.height) * 0.08f;
			float margin = Screen.width * 0.015f;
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
		float panelW = Screen.width * 0.85f;
		float panelH = 0f;

		switch (this.m_panelMode)
		{
			case PanelMode.Main:
				panelH = Screen.height * 0.28f;
				break;
			case PanelMode.Build:
				panelH = Screen.height * 0.35f;
				break;
			case PanelMode.Save:
				panelH = Screen.height * 0.38f;
				break;
			case PanelMode.Load:
				panelH = Screen.height * 0.55f;
				break;
			case PanelMode.ConfirmDelete:
				panelH = Screen.height * 0.24f;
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
		float xMargin = Screen.width * 0.02f;
		float yGap = Screen.height * 0.015f;
		float bh = Screen.height * 0.055f;
		float bw = panelW - xMargin * 2f;
		float cy = py + Screen.height * 0.05f;

		if (GUI.Button(new Rect(px + xMargin, cy, bw, bh), "保存载具"))
		{
			this.m_fileName = "contraption_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
			this.m_panelMode = PanelMode.Save;
		}
		cy += bh + yGap;

		if (GUI.Button(new Rect(px + xMargin, cy, bw, bh), "载入载具"))
		{
			RefreshFileList();
			this.m_panelMode = PanelMode.Load;
		}
		cy += bh + yGap;

		if (GUI.Button(new Rect(px + xMargin, cy, bw, bh), "关闭"))
		{
			this.m_panelOpen = false;
			this.BlockGameInput(false);
		}
	}

	private void DrawBuildPanel(float px, float py, float panelW)
	{
		float xMargin = Screen.width * 0.02f;
		float yGap = Screen.height * 0.015f;
		float bh = Screen.height * 0.055f;
		float bw = panelW - xMargin * 2f;
		float cy = py + Screen.height * 0.05f;

		string infiniteLabel = ConstructionUI.InfinitePartsEnabled ? "✔ 无限零件" : "  无限零件";
		if (GUI.Button(new Rect(px + xMargin, cy, bw, bh), infiniteLabel))
		{
			ConstructionUI.SetInfiniteParts(!ConstructionUI.InfinitePartsEnabled);
		}
		cy += bh + yGap;

		string freeGridLabel = ConstructionUI.FreeGridEnabled ? "✔ 自由建造" : "  自由建造";
		if (GUI.Button(new Rect(px + xMargin, cy, bw, bh), freeGridLabel))
		{
			ConstructionUI.SetFreeBuild(!ConstructionUI.FreeGridEnabled);
		}
		cy += bh + yGap;

		string overlapLabel = ConstructionUI.OverlapEnabled ? "✔ 重叠建造" : "  重叠建造";
		if (GUI.Button(new Rect(px + xMargin, cy, bw, bh), overlapLabel))
		{
			ConstructionUI.OverlapEnabled = !ConstructionUI.OverlapEnabled;
			PlayerPrefs.SetInt("ConstructionUI_Overlap", ConstructionUI.OverlapEnabled ? 1 : 0);
		}
		cy += bh + yGap;

		if (GUI.Button(new Rect(px + xMargin, cy, bw, bh), "关闭"))
		{
			this.m_panelOpen = false;
			this.BlockGameInput(false);
		}
	}

	private void DrawSavePanel(float px, float py, float panelW)
	{
		float xMargin = Screen.width * 0.02f;
		float yGap = Screen.height * 0.015f;
		float bh = Screen.height * 0.055f;
		float bw = panelW - xMargin * 2f;

		if (GUI.Button(new Rect(px + xMargin, py + Screen.height * 0.04f, Screen.width * 0.1f, Screen.height * 0.045f), "返回"))
		{
			this.m_panelMode = PanelMode.Main;
			return;
		}

		GUI.Label(new Rect(px + xMargin, py + Screen.height * 0.12f, bw, Screen.height * 0.035f), "文件名:");

		GUI.SetNextControlName("SaveFileName");
		this.m_fileName = GUI.TextField(new Rect(px + xMargin, py + Screen.height * 0.16f, bw, Screen.height * 0.045f), this.m_fileName);

		if (GUI.Button(new Rect(px + xMargin, py + Screen.height * 0.23f, bw, bh), "💾  保存"))
		{
			string safeName = SanitizeFileName(this.m_fileName);
			if (string.IsNullOrEmpty(safeName))
			{
				safeName = "unnamed";
			}
			SaveContraption(safeName);
			this.m_panelMode = PanelMode.Main;
		}

		if (GUI.Button(new Rect(px + xMargin, py + Screen.height * 0.30f, bw, bh), "取消"))
		{
			this.m_panelMode = PanelMode.Main;
		}
	}

	private void DrawLoadPanel(float px, float py, float panelW, float panelH)
	{
		float xMargin = Screen.width * 0.02f;
		float bw = panelW - xMargin * 2f;

		if (GUI.Button(new Rect(px + xMargin, py + Screen.height * 0.04f, Screen.width * 0.1f, Screen.height * 0.045f), "返回"))
		{
			this.m_panelMode = PanelMode.Main;
			return;
		}

		GUI.Label(new Rect(px + Screen.width * 0.1f, py + Screen.height * 0.043f, bw - Screen.width * 0.12f, Screen.height * 0.045f), "点击文件名载入，点击×删除");

		float listY = py + Screen.height * 0.095f;
		float listH = panelH - Screen.height * 0.11f;

		if (this.m_fileList.Count == 0)
		{
			GUI.Label(new Rect(px + xMargin, listY, bw, Screen.height * 0.06f), "暂无已保存的载具");
			return;
		}

		float itemH = Screen.height * 0.07f;
		this.m_scrollPos = GUI.BeginScrollView(
			new Rect(px + xMargin, listY, bw, listH),
			this.m_scrollPos,
			new Rect(0f, 0f, bw - Screen.width * 0.02f, this.m_fileList.Count * itemH));

		float iy = 0f;
		foreach (string filePath in this.m_fileList)
		{
			string fileName = Path.GetFileNameWithoutExtension(filePath);

			if (GUI.Button(new Rect(0f, iy, bw - Screen.width * 0.08f, Screen.height * 0.065f), fileName))
			{
				LoadContraption(filePath);
				this.m_panelOpen = false;
				this.BlockGameInput(false);
			}

			if (GUI.Button(new Rect(bw - Screen.width * 0.075f, iy + Screen.height * 0.007f, Screen.width * 0.06f, Screen.height * 0.05f), "×"))
			{
				this.m_deleteTarget = filePath;
				this.m_panelMode = PanelMode.ConfirmDelete;
			}

			iy += itemH;
		}

		GUI.EndScrollView();
	}

	private void DrawConfirmDelete(float px, float py, float panelW)
	{
		float xMargin = Screen.width * 0.02f;
		float yGap = Screen.height * 0.015f;
		float bh = Screen.height * 0.055f;
		float bw = panelW - xMargin * 2f;

		string fileName = Path.GetFileNameWithoutExtension(this.m_deleteTarget);
		GUI.Label(new Rect(px + xMargin, py + Screen.height * 0.06f, bw, Screen.height * 0.045f), "确认删除 \"" + fileName + "\"？");

		if (GUI.Button(new Rect(px + xMargin, py + Screen.height * 0.12f, bw, bh), "确认删除"))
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

		if (GUI.Button(new Rect(px + xMargin, py + Screen.height * 0.19f, bw, bh), "取消"))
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
	private bool m_panelOpen;
	private PanelMode m_panelMode;
	private string m_fileName = "";
	private string m_deleteTarget;
	private Vector2 m_scrollPos;
	private List<string> m_fileList = new List<string>();
}
