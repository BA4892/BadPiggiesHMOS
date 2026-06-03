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
			this.m_skin.button.wordWrap = true;
			this.m_skinInitialized = true;
		}

		if (!this.m_panelOpen)
		{
			// Small floating button in bottom-right corner
			float btnSize = 60f;
			float margin = 10f;
			if (GUI.Button(new Rect(Screen.width - btnSize - margin, Screen.height - btnSize - margin, btnSize, btnSize), "载具"))
			{
				this.m_panelOpen = true;
				this.m_showLoadList = false;
				this.RefreshFileList();
			}
		}
		else
		{
			this.DrawPanel();
		}
	}

	private void DrawPanel()
	{
		float panelW = 300f;
		float panelH = this.m_showLoadList ? 350f : 160f;
		float px = (Screen.width - panelW) / 2f;
		float py = (Screen.height - panelH) / 2f;

		GUI.Box(new Rect(px, py, panelW, panelH), "载具存档管理");

		float cy = py + 30f;
		float bw = panelW - 20f;
		float bh = 40f;

		if (!this.m_showLoadList)
		{
			// Save button
			if (GUI.Button(new Rect(px + 10f, cy, bw, bh), "保存当前载具"))
			{
				this.SaveContraption();
			}
			cy += bh + 5f;

			// Load button
			if (GUI.Button(new Rect(px + 10f, cy, bw, bh), "载入已保存的载具"))
			{
				this.RefreshFileList();
				this.m_showLoadList = true;
			}
			cy += bh + 5f;

			// Close button
			if (GUI.Button(new Rect(px + 10f, cy, bw, bh), "关闭"))
			{
				this.m_panelOpen = false;
			}
		}
		else
		{
			// Back button
			if (GUI.Button(new Rect(px + 10f, py + 30f, 60f, 30f), "← 返回"))
			{
				this.m_showLoadList = false;
				return;
			}

			float listY = py + 65f;
			float listH = panelH - 75f;
			this.m_scrollPos = GUI.BeginScrollView(new Rect(px + 10f, listY, bw, listH), this.m_scrollPos, new Rect(0f, 0f, bw - 20f, this.m_fileList.Count * 45f));

			float iy = 0f;
			foreach (string filePath in this.m_fileList)
			{
				string fileName = Path.GetFileNameWithoutExtension(filePath);
				if (GUI.Button(new Rect(0f, iy, bw - 20f, 40f), fileName))
				{
					this.LoadContraption(filePath);
					this.m_panelOpen = false;
				}
				iy += 45f;
			}

			GUI.EndScrollView();
		}
	}

	private void RefreshFileList()
	{
		this.m_fileList.Clear();
		string dir = Application.persistentDataPath + "/contraption_exports";
		if (Directory.Exists(dir))
		{
			this.m_fileList.AddRange(Directory.GetFiles(dir, "*.xml"));
			Array.Sort(this.m_fileList.ToArray());
		}
	}

	private void SaveContraption()
	{
		Contraption contraption = WPFMonoBehaviour.levelManager.ContraptionProto;
		ContraptionDataset dataset = new ContraptionDataset();
		foreach (BasePart part in contraption.Parts)
		{
			dataset.AddPart(part.m_coordX, part.m_coordY, (int)part.m_partType, part.customPartIndex, part.m_gridRotation, part.m_flipped);
		}

		string dir = Application.persistentDataPath + "/contraption_exports";
		Directory.CreateDirectory(dir);
		string path = dir + "/" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".xml";

		XmlSerializer xs = new XmlSerializer(typeof(ContraptionDataset));
		using (StreamWriter sw = new StreamWriter(path))
		{
			xs.Serialize(sw, dataset);
		}

		Debug.Log("载具已保存到: " + path);
	}

	private void LoadContraption(string filePath)
	{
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
					placed.SetRotation(unit.rot);
					if (unit.flipped != placed.m_flipped)
					{
						placed.Flip();
					}
					if (unit.customPartIndex > 0)
					{
						placed.customPartIndex = unit.customPartIndex;
					}
				}
			}
		}

		Debug.Log("已载入: " + Path.GetFileName(filePath));
	}

	private GUISkin m_skin;
	private bool m_skinInitialized;
	private bool m_panelOpen;
	private bool m_showLoadList;
	private Vector2 m_scrollPos;
	private List<string> m_fileList = new List<string>();
}
