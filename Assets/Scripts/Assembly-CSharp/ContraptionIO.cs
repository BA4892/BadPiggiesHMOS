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
			// Right-center button
			float btnSize = 60f;
			float margin = 10f;
			if (GUI.Button(new Rect(Screen.width - btnSize - margin, (Screen.height - btnSize) / 2f, btnSize, btnSize), "载具"))
			{
				this.m_panelOpen = true;
				this.m_panelMode = PanelMode.Main;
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
		float panelW = 340f;
		float panelH = 0f;

		switch (this.m_panelMode)
		{
			case PanelMode.Main:
				panelH = 200f;
				break;
			case PanelMode.Save:
				panelH = 270f;
				break;
			case PanelMode.Load:
				panelH = 420f;
				break;
		}

		float px = (Screen.width - panelW) / 2f;
		float py = (Screen.height - panelH) / 2f;

		// Modal overlay
		// Step 1: Draw invisible buttons around the panel to catch outside clicks only
		// Use a style with no background to avoid button outline/click effects
		if (this.m_blockerStyle == null)
		{
			this.m_blockerStyle = new GUIStyle(GUI.skin.button);
			this.m_blockerStyle.normal.background = null;
			this.m_blockerStyle.active.background = null;
			this.m_blockerStyle.hover.background = null;
			this.m_blockerStyle.focused.background = null;
			this.m_blockerStyle.onNormal.background = null;
			this.m_blockerStyle.onActive.background = null;
			this.m_blockerStyle.onHover.background = null;
			this.m_blockerStyle.onFocused.background = null;
			this.m_blockerStyle.border = new RectOffset();
			this.m_blockerStyle.padding = new RectOffset();
			this.m_blockerStyle.margin = new RectOffset();
			this.m_blockerStyle.overflow = new RectOffset();
		}

		GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), "");

		// Top
		GUI.Button(new Rect(0f, 0f, Screen.width, py), "", this.m_blockerStyle);
		// Bottom
		GUI.Button(new Rect(0f, py + panelH, Screen.width, Screen.height - py - panelH), "", this.m_blockerStyle);
		// Left
		GUI.Button(new Rect(0f, py, px, panelH), "", this.m_blockerStyle);
		// Right
		GUI.Button(new Rect(px + panelW, py, Screen.width - px - panelW, panelH), "", this.m_blockerStyle);

		// Step 2: Draw panel on top (gets events first)
		GUI.Box(new Rect(px, py, panelW, panelH), "载具管理");

		switch (this.m_panelMode)
		{
			case PanelMode.Main:
				DrawMainButtons(px, py, panelW);
				break;
			case PanelMode.Save:
				DrawSavePanel(px, py, panelW);
				break;
			case PanelMode.Load:
				DrawLoadPanel(px, py, panelW, panelH);
				break;
		}
	}

	private void DrawMainButtons(float px, float py, float panelW)
	{
		float cy = py + 35f;
		float bw = panelW - 20f;
		float bh = 45f;

		if (GUI.Button(new Rect(px + 10f, cy, bw, bh), "💾  保存载具"))
		{
			this.m_fileName = "contraption_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
			this.m_panelMode = PanelMode.Save;
		}
		cy += bh + 10f;

		if (GUI.Button(new Rect(px + 10f, cy, bw, bh), "📂  载入载具"))
		{
			this.m_deleteConfirmIndex = -1;
			RefreshFileList();
			this.m_panelMode = PanelMode.Load;
		}
		cy += bh + 10f;

		if (GUI.Button(new Rect(px + 10f, cy, bw, 30f), "关闭"))
		{
			this.m_panelOpen = false;
			this.BlockGameInput(false);
		}
	}

	private void DrawSavePanel(float px, float py, float panelW)
	{
		float bw = panelW - 20f;

		// Back button
		if (GUI.Button(new Rect(px + 10f, py + 30f, 60f, 30f), "← 返回"))
		{
			this.m_panelMode = PanelMode.Main;
			return;
		}

		GUI.Label(new Rect(px + 10f, py + 70f, bw, 25f), "文件名:");

		// Filename text field
		GUI.SetNextControlName("SaveFileName");
		this.m_fileName = GUI.TextField(new Rect(px + 10f, py + 95f, bw, 30f), this.m_fileName);
		GUI.Label(new Rect(px + 10f, py + 128f, bw, 20f), ".xml");

		// Confirm save button
		if (GUI.Button(new Rect(px + 10f, py + 155f, bw, 45f), "💾  保存"))
		{
			string safeName = SanitizeFileName(this.m_fileName);
			if (string.IsNullOrEmpty(safeName))
			{
				safeName = "unnamed";
			}
			SaveContraption(safeName);
			this.m_panelMode = PanelMode.Main;
		}

		// Cancel
		if (GUI.Button(new Rect(px + 10f, py + 210f, bw, 30f), "取消"))
		{
			this.m_panelMode = PanelMode.Main;
		}
	}

	private void DrawLoadPanel(float px, float py, float panelW, float panelH)
	{
		float bw = panelW - 20f;

		// Back button
		if (GUI.Button(new Rect(px + 10f, py + 30f, 60f, 30f), "← 返回"))
		{
			this.m_panelMode = PanelMode.Main;
			return;
		}

		GUI.Label(new Rect(px + 75f, py + 33f, bw - 85f, 30f), "点击文件名载入，点击×删除");

		float listY = py + 65f;
		float listH = panelH - 75f;

		if (this.m_fileList.Count == 0)
		{
			GUI.Label(new Rect(px + 10f, listY, bw, 40f), "暂无已保存的载具");
			return;
		}

		this.m_scrollPos = GUI.BeginScrollView(
			new Rect(px + 10f, listY, bw, listH),
			this.m_scrollPos,
			new Rect(0f, 0f, bw - 20f, this.m_fileList.Count * 50f));

		float iy = 0f;
		foreach (string filePath in this.m_fileList)
		{
			string fileName = Path.GetFileNameWithoutExtension(filePath);

			// Load button (most of the row)
			if (GUI.Button(new Rect(0f, iy, bw - 55f, 45f), fileName))
			{
				LoadContraption(filePath);
				this.m_panelOpen = false;
				this.BlockGameInput(false);
			}

			// Delete button (×)
			if (GUI.Button(new Rect(bw - 50f, iy + 5f, 40f, 35f), "×"))
			{
				if (this.m_deleteConfirmIndex >= 0 && this.m_fileList.IndexOf(filePath) == this.m_deleteConfirmIndex)
				{
					// Second click: confirm delete
					try
					{
						File.Delete(filePath);
						Debug.Log("已删除: " + fileName);
					}
					catch (Exception ex)
					{
						Debug.LogWarning("删除失败: " + ex.Message);
					}
					this.m_deleteConfirmIndex = -1;
					RefreshFileList();
				}
				else
				{
					this.m_deleteConfirmIndex = this.m_fileList.IndexOf(filePath);
				}
			}

			// Show confirmation hint next to the delete button
			if (this.m_deleteConfirmIndex >= 0 && this.m_deleteConfirmIndex < this.m_fileList.Count && this.m_fileList[this.m_deleteConfirmIndex] == filePath)
			{
				GUI.Label(new Rect(bw - 145f, iy + 10f, 100f, 20f), "再点一次删除");
			}

			iy += 50f;
		}

		GUI.EndScrollView();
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
		if (WPFMonoBehaviour.levelManager != null && WPFMonoBehaviour.levelManager.ConstructionUI != null)
		{
			WPFMonoBehaviour.levelManager.ConstructionUI.enabled = !block;
		}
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
		Save,
		Load
	}

	private GUISkin m_skin;
	private GUIStyle m_blockerStyle;
	private bool m_skinInitialized;
	private bool m_panelOpen;
	private PanelMode m_panelMode;
	private string m_fileName = "";
	private int m_deleteConfirmIndex = -1;
	private Vector2 m_scrollPos;
	private List<string> m_fileList = new List<string>();
}
