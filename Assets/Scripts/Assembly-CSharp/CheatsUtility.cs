using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public class CheatsUtility : WPFMonoBehaviour
{
	private void Start()
	{
		float dpi = Screen.dpi;
		if (dpi < 1f)
		{
			this.m_buttonHeight = (float)Screen.height * 0.166666672f;
			this.m_buttonWidth = (float)Screen.width * 0.3125f;
		}
		else
		{
			float num = (float)Screen.width / dpi * 0.5f;
			this.rowItems = Mathf.Clamp((int)num, 3, 10);
			this.m_buttonWidth = (float)Screen.width * (1f / (1.1f * (float)this.rowItems));
			float value = (float)Screen.height / dpi;
			this.m_buttonHeight = (float)Screen.height * (1f / Mathf.Clamp(value, 3f, 10f));
		}
		string text = "sir";
		if (!string.IsNullOrEmpty(SystemInfo.deviceName))
		{
			text = SystemInfo.deviceName;
		}
		if (text.Length > 10)
		{
			text = "\n" + text;
		}
		this.textMesh.text = "你好, " + text;
	}

	private void DrawButton(string label, Action onClick)
	{
		if (this.currentButtonIndex == 0 || this.currentButtonIndex % this.rowItems == 0)
		{
			if (this.currentButtonIndex != 0)
			{
				GUILayout.EndHorizontal();
			}
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		}
		if (GUILayout.Button(label, new GUILayoutOption[]
		{
			GUILayout.Width(this.m_buttonWidth),
			GUILayout.Height(this.m_buttonHeight)
		}) && onClick != null)
		{
			onClick();
		}
		this.currentButtonIndex++;
	}

	private void BeginGrid()
	{
		this.currentButtonIndex = 0;
	}

	private void EndGrid()
	{
		GUILayout.EndHorizontal();
	}

	private void OnGUI()
	{
		if (!this.skinInitialized)
		{
			this.cheatSkin = GUI.skin;
			float dpi = Screen.dpi;
			if (dpi > 1f)
			{
				this.cheatSkin.label.fontSize = Mathf.FloorToInt(0.1f * dpi + 2f);
				this.cheatSkin.button.fontSize = Mathf.FloorToInt(0.1f * dpi + 2f);
			}
			else
			{
				this.cheatSkin.label.fontSize = Mathf.FloorToInt(15f);
				this.cheatSkin.button.fontSize = Mathf.FloorToInt(15f);
			}
			this.cheatSkin.button.wordWrap = true;
			GUI.skin.verticalScrollbar.fixedWidth = (float)Screen.width * 0.05f;
			GUI.skin.verticalScrollbarThumb.fixedWidth = (float)Screen.width * 0.05f;
			this.skinInitialized = true;
		}
		this.scrollbarPosition = GUILayout.BeginScrollView(this.scrollbarPosition, new GUILayoutOption[]
		{
			GUILayout.Width((float)Screen.width),
			GUILayout.Height((float)Screen.height - (float)Screen.height * 0.1f)
		});
		this.BeginGrid();
		int gameModeIndex = UserSettings.GetInt("game_mode", 0);
		if (gameModeIndex >= 0 && gameModeIndex < CheatsUtility.gameModeNames.Count)
		{
			this.DrawButton("切换游戏模式:\n" + CheatsUtility.gameModeNames[gameModeIndex], delegate
			{
				gameModeIndex++;
				if (gameModeIndex >= CheatsUtility.gameModeNames.Count)
				{
					gameModeIndex = 0;
				}
				if (gameModeIndex == 0)
				{
					UserSettings.DeleteKey("game_mode");
				}
				else
				{
					UserSettings.SetInt("game_mode", gameModeIndex);
				}
			});
		}
		this.DrawButton("重置进度", delegate
		{
			GameProgress.DeleteAll();
			GameProgress.InitializeGameProgressData();
			GameProgress.Save();
			UserSettings.DeleteAll();
			UserSettings.Save();
			if (Singleton<DailyChallenge>.IsInstantiated() && Singleton<DailyChallenge>.Instance.Initialized)
			{
				Singleton<DailyChallenge>.Instance.ForceNewChallenge();
			}
		});
		this.DrawButton("导出载具", delegate
		{
			if (WPFMonoBehaviour.levelManager != null && WPFMonoBehaviour.levelManager.gameState == LevelManager.GameState.Building)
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
				Debug.Log("载具已导出到: " + path);
			}
			else
			{
				Debug.LogWarning("请在编辑模式下使用此功能");
			}
		});
		this.DrawButton("导入载具", delegate
		{
			string dir = Application.persistentDataPath + "/contraption_exports";
			if (!Directory.Exists(dir))
			{
				Debug.LogWarning("没有找到保存的载具文件");
				return;
			}
			string[] files = Directory.GetFiles(dir, "*.xml");
			if (this.m_importFileIndex >= files.Length)
			{
				this.m_importFileIndex = 0;
			}
			if (files.Length == 0)
			{
				Debug.LogWarning("没有找到保存的载具文件");
				return;
			}
			if (files.Length == 1)
			{
				this.m_importFileIndex = 0;
			}
			string selected = files[this.m_importFileIndex];
			if (WPFMonoBehaviour.levelManager != null && WPFMonoBehaviour.levelManager.gameState == LevelManager.GameState.Building)
			{
				XmlSerializer xs = new XmlSerializer(typeof(ContraptionDataset));
				ContraptionDataset loaded;
				using (StreamReader sr = new StreamReader(selected))
				{
					loaded = (xs.Deserialize(sr) as ContraptionDataset);
				}
				if (loaded != null && loaded.ContraptionDatasetList.Count > 0)
				{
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
					Debug.Log("已导入: " + Path.GetFileName(selected));
				}
			}
			else
			{
				Debug.LogWarning("请在编辑模式下使用此功能");
			}
		});
		this.DrawButton("全部关卡1星", delegate
		{
			foreach (Episode episode in WPFMonoBehaviour.gameData.m_episodeLevels)
			{
				for (int i = 0; i < episode.LevelInfos.Count; i++)
				{
					this.SetStarsCompletion(episode.LevelInfos[i], 1);
				}
			}
		});
		this.DrawButton("全部关卡3星（差一关）", delegate
		{
			foreach (Episode episode in WPFMonoBehaviour.gameData.m_episodeLevels)
			{
				int num = UnityEngine.Random.Range(0, episode.LevelInfos.Count - 3);
				for (int i = 0; i < episode.LevelInfos.Count - 2; i++)
				{
					if (i != num)
					{
						this.SetStarsCompletion(episode.LevelInfos[i], 3);
					}
				}
			}
		});
		this.DrawButton("全部关卡3星", delegate
		{
			foreach (Episode episode in WPFMonoBehaviour.gameData.m_episodeLevels)
			{
				for (int i = 0; i < episode.LevelInfos.Count; i++)
				{
					this.SetStarsCompletion(episode.LevelInfos[i], 3);
				}
			}
		});
		this.DrawButton("解锁所有沙盒星盒", delegate
		{
			foreach (SandboxLevels.LevelData levelData in WPFMonoBehaviour.gameData.m_sandboxLevels.Levels)
			{
				for (int i = 0; i < levelData.m_starBoxCount; i++)
				{
					if (i < 10)
					{
						GameProgress.AddSandboxStar(levelData.SceneName, "StarBox0" + i, false);
					}
					else
					{
						GameProgress.AddSandboxStar(levelData.SceneName, "StarBox" + i, false);
					}
				}
			}
		});
		this.DrawButton("沙盒零件无限", delegate
		{
			IEnumerator enumerator = Enum.GetValues(typeof(BasePart.PartType)).GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					BasePart.PartType partType = (BasePart.PartType)obj;
					if (partType != BasePart.PartType.Unknown && partType != BasePart.PartType.ObsoleteWheel && partType != BasePart.PartType.JetEngine)
					{
						int sandboxPartCount = GameProgress.GetSandboxPartCount(partType);
						GameProgress.AddSandboxParts(partType, 99 - sandboxPartCount, false);
					}
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = (enumerator as IDisposable)) != null)
				{
					disposable.Dispose();
				}
			}
		});
		this.DrawButton("解锁所有关卡", delegate
		{
			GameProgress.SetBool("UnlockAllLevels", true, GameProgress.Location.Local);
		});
		this.DrawButton("恢复内购", delegate
		{
			Singleton<IapManager>.Instance.RestorePurchasedItems();
		});
		this.DrawButton("重置内购", delegate
		{
			GameProgress.SetBool("ResetIAPs", true, GameProgress.Location.Local);
		});
		this.DrawButton("添加10个蓝图", delegate
		{
			GameProgress.AddBluePrints(10);
		});
		this.DrawButton("添加木箱", delegate
		{
			GameProgress.AddLootcrate(LootCrateType.Wood, 1);
		});
		this.DrawButton("添加铁箱", delegate
		{
			GameProgress.AddLootcrate(LootCrateType.Metal, 1);
		});
		this.DrawButton("添加金箱", delegate
		{
			GameProgress.AddLootcrate(LootCrateType.Gold, 1);
		});
		this.DrawButton("添加10个胶水/磁铁/加速/夜视", delegate
		{
			GameProgress.AddSuperGlue(10);
			GameProgress.AddSuperMagnet(10);
			GameProgress.AddTurboCharge(10);
			GameProgress.AddNightVision(10);
		});
		this.DrawButton("解锁所有沙盒", delegate
		{
			GameProgress.UnlockButton("EpisodeButtonSandbox");
			foreach (SandboxLevels.LevelData levelData in WPFMonoBehaviour.gameData.m_sandboxLevels.Levels)
			{
				if (!(levelData.m_identifier == "S-F") && !(levelData.m_identifier == "S-M"))
				{
					GameProgress.SetSandboxUnlocked(levelData.m_identifier, true);
				}
			}
		});
		this.DrawButton("解锁梦幻场地", delegate
		{
			GameProgress.SetSandboxUnlocked("S-F", true);
		});
		this.DrawButton("解锁小猪冒险", delegate
		{
			GameProgress.SetSandboxUnlocked("S-M", true);
		});
		this.DrawButton("解锁iOS完整版", delegate
		{
			GameProgress.SetFullVersionUnlocked(true);
		});
		this.DrawButton("模拟1.8.0安装版本（需重启游戏）", delegate
		{
			GameProgress.SetString("InstallVersion", "1.8.0", GameProgress.Location.Local);
			GameProgress.DeleteKey("LastKnownVersion", GameProgress.Location.Local);
		});
		this.DrawButton("解锁竞速关卡并全3星（除最后一关）", delegate
		{
			List<RaceLevels.LevelData> levels = WPFMonoBehaviour.gameData.m_raceLevels.Levels;
			for (int i = 0; i < levels.Count - 1; i++)
			{
				GameProgress.SetInt(levels[i].m_identifier + "_stars", 3, GameProgress.Location.Local);
				GameProgress.SetBestTime(levels[i].SceneName, 10f);
				GameProgress.SetRaceLevelUnlocked(levels[i].m_identifier, true);
			}
		});
		this.DrawButton("添加甜品", delegate
		{
			int count = WPFMonoBehaviour.gameData.m_desserts.Count;
			int num = UnityEngine.Random.Range(1, count);
			for (int i = 0; i < num; i++)
			{
				string name = WPFMonoBehaviour.gameData.m_desserts[UnityEngine.Random.Range(0, count)].name;
				GameProgress.AddDesserts(name, UnityEngine.Random.Range(1, 6));
			}
		});
		this.DrawButton("启用基础机械师", delegate
		{
			GameProgress.SetBool("PermanentBlueprint", true, GameProgress.Location.Local);
		});
		this.DrawButton("测试强制更新（需手动重启应用）", delegate
		{
			GameProgress.SetInt(CheatsUtility.versionStatusCheat, 3, GameProgress.Location.Local);
		});
		this.DrawButton("测试可选更新（需手动重启应用）", delegate
		{
			GameProgress.SetInt(CheatsUtility.versionStatusCheat, 1, GameProgress.Location.Local);
		});
		this.DrawButton("解锁所有免费关卡", delegate
		{
			GameProgress.SetBool("UnlockAllFreeLevels", true, GameProgress.Location.Local);
		});
		if (Singleton<RewardSystem>.IsInstantiated())
		{
			string text = "奖励计时切换\n奖励时间/重置时间\n";
			switch (Singleton<RewardSystem>.Instance.GetTimerMode())
			{
				case 0:
					text += "24小时/48小时";
					break;
				case 1:
					text += "15分钟/30分钟";
					break;
				case 2:
					text += "5分钟/15分钟";
					break;
				case 3:
					text += "1分钟/1分15秒";
					break;
				case 4:
					text += "5秒/10秒";
					break;
			}
			this.DrawButton(text, delegate
			{
				Singleton<RewardSystem>.Instance.ChangeTimerMode();
			});
		}
		this.DrawButton("重置猪鼻介绍", delegate
		{
			GameProgress.SetInt("show_count_snout_intro", 0, GameProgress.Location.Local);
		});
		this.DrawButton("添加1000猪鼻币", delegate
		{
			GameProgress.AddSnoutCoins(1000);
		});
		this.DrawButton("添加100废料", delegate
		{
			GameProgress.AddScrap(100);
		});
		this.DrawButton("解锁所有自定义零件", delegate
		{
			this.UnlockParts(BasePart.PartTier.Common);
			this.UnlockParts(BasePart.PartTier.Rare);
			this.UnlockParts(BasePart.PartTier.Epic);
			this.UnlockParts(BasePart.PartTier.Legendary);
		});
		this.DrawButton("解锁所有普通零件", delegate
		{
			this.UnlockParts(BasePart.PartTier.Common);
		});
		this.DrawButton("解锁所有稀有零件", delegate
		{
			this.UnlockParts(BasePart.PartTier.Rare);
		});
		this.DrawButton("解锁所有史诗零件", delegate
		{
			this.UnlockParts(BasePart.PartTier.Epic);
		});
		this.DrawButton("解锁所有传说零件", delegate
		{
			this.UnlockParts(BasePart.PartTier.Legendary);
		});
		this.DrawButton("解锁所有可制作物品", delegate
		{
			this.UnlockParts(BasePart.PartTier.Common, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
			this.UnlockParts(BasePart.PartTier.Rare, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
			this.UnlockParts(BasePart.PartTier.Epic, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
			this.UnlockParts(BasePart.PartTier.Legendary, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable);
		});
		this.DrawButton("重置工坊教程", delegate
		{
			GameProgress.DeleteKey("Workshop_Tutorial", GameProgress.Location.Local);
		});
		this.DrawButton("重置宝箱活动弹窗", delegate
		{
			GameProgress.SetBool("CrateCrazeSale_shown", false, GameProgress.Location.Local);
		});
		bool processPurchases = GameProgress.GetBool("Process_purchases", true, GameProgress.Location.Local, null);
		this.DrawButton((!processPurchases) ? "不处理购买" : "处理购买", delegate
		{
			GameProgress.SetBool("Process_purchases", !processPurchases, GameProgress.Location.Local);
		});
		this.DrawButton("崩溃客户端", delegate
		{
			string text2 = null;
			text2 = text2.ToString();
		});
		this.DrawButton("强制垃圾回收", delegate
		{
			GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced);
		});
		bool fastNotifications = GameProgress.GetBool("fast_notifications", false, GameProgress.Location.Local, null);
		this.DrawButton((!fastNotifications) ? "使用更快的通知间隔" : "使用实时通知间隔", delegate
		{
			GameProgress.SetBool("fast_notifications", !fastNotifications, GameProgress.Location.Local);
		});
		if (GameProgress.HasKey("notification_clicked", GameProgress.Location.Local, null))
		{
			this.DrawButton("点击过的通知:\n" + GameProgress.GetString("notification_clicked", "null", GameProgress.Location.Local, null), null);
		}
		this.DrawButton("清除PlayerPrefs", delegate
		{
			PlayerPrefs.DeleteAll();
		});
		this.DrawButton("获取除一个外的所有自定义", delegate
		{
			for (int i = 1; i < 4; i++)
			{
				List<BasePart> allTierParts = CustomizationManager.GetAllTierParts((BasePart.PartTier)i, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable | CustomizationManager.PartFlags.Rewardable);
				for (int j = 0; j < allTierParts.Count - 1; j++)
				{
					CustomizationManager.UnlockPart(allTierParts[j], "Cheat");
				}
			}
		});
		this.DrawButton("重置等级为1", delegate
		{
			GameProgress.SetInt("player_level", 1, GameProgress.Location.Local);
			GameProgress.SetInt("player_experience", 0, GameProgress.Location.Local);
			GameProgress.SetInt("player_pending_experience", -1, GameProgress.Location.Local);
		});
		this.DrawButton("设置等级为5", delegate
		{
			GameProgress.SetInt("player_level", 5, GameProgress.Location.Local);
			GameProgress.SetInt("player_experience", 0, GameProgress.Location.Local);
			GameProgress.SetInt("player_pending_experience", -1, GameProgress.Location.Local);
		});
		this.DrawButton("强制本地游戏配置 '" + GameProgress.GetBool("ForceLocalGameConfiguration", false, GameProgress.Location.Local, null) + "'（需重启）", delegate
		{
		});
		if (GameProgress.HasKey("cup_advance_cheat", GameProgress.Location.Local, null))
		{
			this.DrawButton(string.Concat(new object[]
			{
				"当前杯赛:\n",
				CakeRaceMenu.GetCurrentLeaderboardCup().ToString(),
				"\n下一杯赛:\n",
				(PlayFabLeaderboard.Leaderboard)GameProgress.GetInt("cup_advance_cheat", 1, GameProgress.Location.Local, null)
			}), delegate
			{
			});
			int rankCheat = GameProgress.GetInt("cup_rank_cheat", 0, GameProgress.Location.Local, null);
			this.DrawButton((!GameProgress.HasKey("cup_rank_cheat", GameProgress.Location.Local, null)) ? "启用排名作弊" : ("当前排名:\n" + rankCheat.ToString() + "\n降低排名?"), delegate
			{
				switch (rankCheat)
				{
					case 1:
					case 2:
						break;
					case 3:
						rankCheat = 5;
						goto IL_E6;
					default:
						if (rankCheat == 50)
						{
							rankCheat = 100;
							goto IL_E6;
						}
						if (rankCheat == 100)
						{
							rankCheat = 250;
							goto IL_E6;
						}
						if (rankCheat == 250)
						{
							rankCheat = 500;
							goto IL_E6;
						}
						if (rankCheat != 500)
						{
							rankCheat = 1;
							goto IL_E6;
						}
						break;
					case 5:
						rankCheat = 10;
						goto IL_E6;
					case 10:
						rankCheat = 50;
						goto IL_E6;
				}
				rankCheat++;
				IL_E6:
				GameProgress.SetInt("cup_rank_cheat", rankCheat, GameProgress.Location.Local);
			});
		}
		else
		{
			this.DrawButton("当前杯赛:\n" + CakeRaceMenu.GetCurrentLeaderboardCup().ToString() + "\n晋级下一杯赛", delegate
			{
				int value = (int)(1 + CakeRaceMenu.GetCurrentLeaderboardCup());
				value = Mathf.Clamp(value, (int)PlayFabLeaderboard.LowestCup(), (int)PlayFabLeaderboard.HighestCup());
				GameProgress.SetInt("cup_advance_cheat", value, GameProgress.Location.Local);
				if (GameProgress.HasKey("cup_rank_cheat", GameProgress.Location.Local, null))
				{
					GameProgress.DeleteKey("cup_rank_cheat", GameProgress.Location.Local);
				}
			});
		}
		this.DrawButton("重置杯赛作弊", delegate
		{
			if (GameProgress.HasKey("cup_advance_cheat", GameProgress.Location.Local, null))
			{
				GameProgress.DeleteKey("cup_advance_cheat", GameProgress.Location.Local);
			}
			if (GameProgress.HasKey("cup_rank_cheat", GameProgress.Location.Local, null))
			{
				GameProgress.DeleteKey("cup_rank_cheat", GameProgress.Location.Local);
			}
			GameProgress.SetInt("cake_race_current_cup", CakeRaceMenu.GetCupIndexFromPlayerLevel(), GameProgress.Location.Local);
		});
		int leaderboardTestAmount = GameProgress.GetInt("cheat_leaderboard_test", -1, GameProgress.Location.Local, null);
		if (leaderboardTestAmount < 0)
		{
			this.DrawButton("生成测试排行榜", delegate
			{
				GameProgress.SetInt("cheat_leaderboard_test", 0, GameProgress.Location.Local);
			});
		}
		else
		{
			this.DrawButton("测试排行榜人数:\n" + leaderboardTestAmount.ToString(), delegate
			{
				switch (leaderboardTestAmount)
				{
					case 0:
					case 1:
					case 2:
					case 3:
					case 4:
						break;
					case 5:
						leaderboardTestAmount = 8;
						goto IL_1D7;
					default:
						switch (leaderboardTestAmount)
						{
							case 500:
							case 501:
							case 502:
								break;
							default:
								if (leaderboardTestAmount == 25)
								{
									leaderboardTestAmount = 50;
									goto IL_1D7;
								}
								if (leaderboardTestAmount == 50)
								{
									leaderboardTestAmount = 75;
									goto IL_1D7;
								}
								if (leaderboardTestAmount == 75)
								{
									leaderboardTestAmount = 100;
									goto IL_1D7;
								}
								if (leaderboardTestAmount == 100)
								{
									leaderboardTestAmount = 175;
									goto IL_1D7;
								}
								if (leaderboardTestAmount == 175)
								{
									leaderboardTestAmount = 250;
									goto IL_1D7;
								}
								if (leaderboardTestAmount == 250)
								{
									leaderboardTestAmount = 425;
									goto IL_1D7;
								}
								if (leaderboardTestAmount != 425)
								{
									leaderboardTestAmount = 0;
									goto IL_1D7;
								}
								leaderboardTestAmount = 500;
								goto IL_1D7;
						}
						break;
					case 8:
						leaderboardTestAmount = 10;
						goto IL_1D7;
					case 10:
						leaderboardTestAmount = 25;
						goto IL_1D7;
				}
				leaderboardTestAmount++;
				IL_1D7:
				GameProgress.SetInt("cheat_leaderboard_test", leaderboardTestAmount, GameProgress.Location.Local);
			});
			int leaderboardRankCheat = GameProgress.GetInt("cheat_leaderboard_test_local_rank", -1, GameProgress.Location.Local, null);
			this.DrawButton("作弊玩家排名: " + (leaderboardRankCheat + 1), delegate
			{
				switch (leaderboardRankCheat + 1)
				{
					case 0:
						leaderboardRankCheat = 0;
						break;
					case 1:
						leaderboardRankCheat = 1;
						break;
					case 2:
						leaderboardRankCheat = 2;
						break;
					case 3:
						leaderboardRankCheat = 3;
						break;
					case 4:
						leaderboardRankCheat = 4;
						break;
					case 5:
						leaderboardRankCheat = 9;
						break;
					default:
						if (leaderboardRankCheat != 24)
						{
							if (leaderboardRankCheat != 49)
							{
								if (leaderboardRankCheat != 149)
								{
									if (leaderboardRankCheat != 499)
									{
										if (leaderboardRankCheat != 999)
										{
											if (leaderboardRankCheat != 9999)
											{
												if (leaderboardRankCheat == 99999)
												{
													leaderboardRankCheat = -1;
												}
											}
											else
											{
												leaderboardRankCheat = 99999;
											}
										}
										else
										{
											leaderboardRankCheat = 9999;
										}
									}
									else
									{
										leaderboardRankCheat = 999;
									}
								}
								else
								{
									leaderboardRankCheat = 499;
								}
							}
							else
							{
								leaderboardRankCheat = 149;
							}
						}
						else
						{
							leaderboardRankCheat = 49;
						}
						break;
					case 10:
						leaderboardRankCheat = 24;
						break;
				}
				GameProgress.SetInt("cheat_leaderboard_test_local_rank", leaderboardRankCheat, GameProgress.Location.Local);
			});
			this.DrawButton("清除测试排行榜", delegate
			{
				GameProgress.DeleteKey("cheat_leaderboard_test", GameProgress.Location.Local);
				GameProgress.DeleteKey("cheat_leaderboard_test_local_rank", GameProgress.Location.Local);
			});
		}
		this.DrawButton("重置外星机器", delegate
		{
			if (GameProgress.HasKey("AlienCraftingMachineShown", GameProgress.Location.Local, null))
			{
				GameProgress.DeleteKey("AlienCraftingMachineShown", GameProgress.Location.Local);
			}
		});
		this.DrawButton("重置蛋糕赛解锁", delegate
		{
			if (GameProgress.HasKey("CakeRaceUnlockShown", GameProgress.Location.Local, null))
			{
				GameProgress.SetBool("CakeRaceUnlockShown", false, GameProgress.Location.Local);
			}
			if (GameProgress.HasKey("UnlockShown_CakeRaceButton", GameProgress.Location.Local, null))
			{
				GameProgress.SetBool("UnlockShown_CakeRaceButton", false, GameProgress.Location.Local);
			}
		});
		this.DrawButton("跳过蛋糕赛教程", delegate
		{
			int @int = GameProgress.GetInt("cake_race_total_wins", 0, GameProgress.Location.Local, null);
			if (@int < 7)
			{
				GameProgress.SetInt("cake_race_total_wins", 7, GameProgress.Location.Local);
			}
		});
		this.EndGrid();
		GUILayout.EndScrollView();
		GUI.Label(new Rect((float)Screen.width * 0.9f, (float)Screen.height * 0.93f, (float)Screen.width * 0.1f, (float)Screen.height * 0.1f), string.Concat(new string[]
		{
			"调试\n(v",
			Singleton<BuildCustomizationLoader>.Instance.ApplicationVersion,
			" - ",
			Singleton<BuildCustomizationLoader>.Instance.SVNRevisionNumber,
			")"
		}));
		if (GUI.Button(new Rect((float)Screen.width * 0.2f, (float)Screen.height * 0.92f, (float)Screen.width * 0.6f, (float)Screen.height * 0.08f), "返回主菜单"))
		{
			Singleton<GameManager>.Instance.LoadMainMenu(false);
		}
		GUI.skin = null;
	}

	private void UnlockParts(BasePart.PartTier tier)
	{
		List<BasePart> allTierParts = CustomizationManager.GetAllTierParts(tier, CustomizationManager.PartFlags.Locked | CustomizationManager.PartFlags.Craftable | CustomizationManager.PartFlags.Rewardable);
		if (allTierParts == null || allTierParts.Count == 0)
		{
			return;
		}
		for (int i = 0; i < allTierParts.Count; i++)
		{
			CustomizationManager.UnlockPart(allTierParts[i], "Cheat");
		}
	}

	private void UnlockParts(BasePart.PartTier tier, CustomizationManager.PartFlags flags)
	{
		List<BasePart> allTierParts = CustomizationManager.GetAllTierParts(tier, flags);
		if (allTierParts == null || allTierParts.Count == 0)
		{
			return;
		}
		for (int i = 0; i < allTierParts.Count; i++)
		{
			CustomizationManager.UnlockPart(allTierParts[i], "Cheat");
		}
	}

	private void SetStarsCompletion(EpisodeLevelInfo level, int starCount)
	{
		int num = Mathf.Clamp(starCount, 0, 3);
		GameProgress.SetInt(level.sceneName + "_stars", num, GameProgress.Location.Local);
		GameProgress.SetLevelCompleted(level.sceneName);
		if (num > 0)
		{
			GameProgress.SetChallengeCompleted(level.sceneName, 0, true, true);
		}
		if (num > 1)
		{
			GameProgress.SetChallengeCompleted(level.sceneName, 1, true, true);
		}
		if (num > 2)
		{
			GameProgress.SetChallengeCompleted(level.sceneName, 2, true, true);
		}
	}

	private void OnDeviceRegistered(bool result)
	{
		if (result)
		{
			GameProgress.SetBool("TestDeviceRegistered", true, GameProgress.Location.Local);
		}
		this.m_isRegisteringDevice = false;
	}

	private void OnDeviceUnregistered(bool result)
	{
		if (result)
		{
			GameProgress.SetBool("TestDeviceRegistered", false, GameProgress.Location.Local);
		}
		this.m_isRegisteringDevice = false;
	}

	[SerializeField]
	private TextMesh textMesh;

	private float m_buttonHeight;

	private float m_buttonWidth;

	private bool m_isRegisteringDevice;

	private GUISkin cheatSkin;

	private bool skinInitialized;

	private Vector2 scrollbarPosition = Vector2.zero;

	private int m_importFileIndex;

	private int rowItems = 3;

	public static string versionStatusCheat = "cheatMimicOlderVersion";

	private static List<string> gameModeNames = new List<string>
	{
		"None",
		"蛋糕赛\n预览模式"
	};

	private int currentButtonIndex;
}
