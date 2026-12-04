# Mini Escape 3D

一个用 Unity 2022.3 做的 3D 第一人称迷你密室逃脱。全部场景由基础几何体搭建，不依赖外部美术资源。

## 玩法

0. 启动后先进入登录界面：可以注册新账号、用已有账号登录，或点"以游客身份进入"直接开始。
1. 在第一间房找到黄铜钥匙，按 `E` 拾取，打开第一道门。
2. 第二间房桌上有一张纸条，密码是 `314`；走到第二道门前按 `E` 打开密码盘，输入 `314`。
3. 第三间房收集 3 颗能量球，回到出口按 `E` 开门。
4. 穿过出口即通关，界面显示用时。

操作：

- `WASD` 移动
- 鼠标环视
- `Shift` 疾跑
- `Space` 跳跃
- `E` 交互
- `Esc` 释放鼠标 / 关闭密码盘
- 通关后 `R` 重新开始

## 项目结构

- `Assets/Scenes/EscapeRoom.unity`：游戏场景
- `Assets/Scripts/MiniEscapeGame.cs`：流程、UI、计时、通关逻辑
- `Assets/Scripts/FirstPersonController.cs`：第一人称移动
- `Assets/Scripts/DoorController.cs`：门与交互提示
- `Assets/Scripts/KeyPickup.cs` / `NotePickup.cs` / `OrbPickup.cs`：收集物
- `Assets/Scripts/ExitZone.cs`：通关触发区
- `Assets/Scripts/LoginUI.cs`：登录 / 注册界面（本地账号，`PlayerPrefs` + MD5 摘要）
- `Assets/Editor/EscapeRoomSceneBuilder.cs`：一键重建场景的编辑器脚本
- `Assets/Editor/EscapeRoomValidator.cs`：场景自检脚本

## 打开项目

使用 Unity Hub 打开本目录，Unity 版本：`2022.3.62f1`。打开后直接运行 `Assets/Scenes/EscapeRoom.unity` 即可游玩。

如果需要重新生成场景，在 Unity 菜单中选择：

`Tools > Mini Escape 3D > Build Escape Room Scene`

自检菜单：

`Tools > Mini Escape 3D > Validate Escape Room Scene`

## 备注

项目刻意保持简单：没有使用外部模型、动画或音频资源，所有内容都是代码和配置生成，方便作为 Unity 入门练习继续改造。
