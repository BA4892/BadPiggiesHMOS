# Rise and Swine — 鸿蒙版

> 基于 [Bad-Piggies-Original](https://github.com/BP-Innovation/Bad-Piggies-Original)（原 `bad-piggies-2.3.6`）的维护分支，适配 **鸿蒙 (OpenHarmony)** 平台。

已测试平台：**PC、Mac & Linux 独立版、Android、WebGL**，以及 **鸿蒙系统设备**。

---

## 工程说明

| 项目 | 说明 |
|------|------|
| 引擎 | **团结引擎 1.9.1**（基于 Unity 2022.3.62t9） |
| 包名 | `com.rovio.badpiggies`（OpenHarmony） |
| 脚本后端 | IL2CPP |
| 目标架构 | ARM64 |
| 默认帧率 | 120 FPS |
| 界面语言 | 中文 |

### 升级迁移内容

- Unity 2018.4 → 团结引擎 1.9.1（Unity 2022.3）
- 移除已废弃 API：`GUIText`、`GUITexture`、`GUILayer` → 替换为 `UI.Text`、`RawImage`
- 配置原生鸿蒙构建目标
- 汉化破解器面板所有按钮文本
- AssetBundle 加载超时保护，防止 Editor 模式下卡死

---

## 名称由来

我怀疑《捣蛋猪》在发布前的原名是 *"When Pigs Fly"*（正好是正式版中某个章节的名称）。*"Rise and Swine"* 同样是游戏中的一个章节，它取代了 *When Pigs Fly* 成为第二章，因此我将本项目以此命名。

---

## 构建方法

### 1. 克隆项目

```bash
git clone https://gitcode.com/LiquidStudio/BadPiggiesHMOS.git
```

然后在团结引擎 1.9.1+ 中打开项目。

### 2. 构建 AssetBundles

在 Unity 菜单栏中执行：
```
Assets > Build AssetBundles
```
此操作会自动将所有 `.unity3d` 文件从 `Assets/AssetBundles/` 复制到 `StreamingAssets/AssetBundles/`。

### 3. 运行 / 打包

- **Editor 测试**：直接点击 Play 按钮
- **鸿蒙打包**：`File > Build Settings` → 选择 **OpenHarmony** → `Build` → 用 DevEco Studio 打开生成工程，签名打包为 `.hap`
- **其他平台**：选择对应平台后按相同流程构建

---

## 开源许可

本项目基于原仓库的开源许可协议。详情请见 [LICENSE](./LICENSE) 文件。
