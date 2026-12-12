# X-4 城堡通关与重开规则验收 · 2026-12-12

原版 1-4～8-4、日版 J-1-4～J-8-4，共 16 座城堡，均从关卡开局用连续操作到达斧头，并继续验证进入下一世界或最终通关结局。最终独立重放：`CASTLE_ALL_REPLAY failed=0`。

## 验证方法与结果

每次重放从 `NewGame` 和帧时钟 0 开始，初始小马里奥，使用游戏实际的 `Step(Controls)`、敌人、碰撞、火棒、水管与城堡结算逻辑。连续通关重放没有传送玩家、注入迷宫答案、开启无敌或修改地形。输入包含正常等待、助跑、跳跃、游泳和进管；表中时间为到达斧头前的模拟游戏时间，结算另行等待。

| 关卡 | 结果 | 操作帧数 | 游戏时间 | 结算结果 |
| --- | --- | ---: | ---: | --- |
| 1-4 | 通过 | 900 | 15.0 秒 | 2-1 Playing |
| 2-4 | 通过 | 894 | 14.9 秒 | 3-1 Playing |
| 3-4 | 通过 | 924 | 15.4 秒 | 4-1 Playing |
| 4-4 | 通过 | 1551 | 25.8 秒 | 5-1 Playing |
| 5-4 | 通过 | 1829 | 30.4 秒 | 6-1 Playing |
| 6-4 | 通过 | 966 | 16.1 秒 | 7-1 Playing |
| 7-4 | 通过 | 1578 | 26.3 秒 | 8-1 Playing |
| 8-4 | 通过 | 3659 | 60.9 秒 | 8-4 Victory |
| J-1-4 | 通过 | 1062 | 17.7 秒 | J-2-1 Playing |
| J-2-4 | 通过 | 1096 | 18.2 秒 | J-3-1 Playing |
| J-3-4 | 通过 | 1432 | 23.8 秒 | J-4-1 Playing |
| J-4-4 | 通过 | 1906 | 31.7 秒 | J-5-1 Playing |
| J-5-4 | 通过 | 2093 | 34.8 秒 | J-6-1 Playing |
| J-6-4 | 通过 | 2126 | 35.4 秒 | J-7-1 Playing |
| J-7-4 | 通过 | 2416 | 40.2 秒 | J-8-1 Playing |
| J-8-4 | 通过 | 5434 | 90.4 秒 | J-8-4 Victory |

逐帧输入和最终结果保存在 [CastleTraversal](CastleTraversal/)。`*-inputs.txt` 每行依次为：方向（-1/0/1）、加速、跳跃保持、跳跃按下沿、下方向；后四列为 0/1。[manifest.json](CastleTraversal/manifest.json) 记录输入文件 SHA-256。

## 实际修复

- 日版 3-4、6-4、8-4 的迷宫判定：根据原版 `LoopCmdPageNumber` / `LoopCmdYPosition` 换算原生坐标。旧版把解析器命令的位置当成玩家判定点，并把所需脚底高度多算了 16px，导致部分正确路线无法通过。
- 日版错误路线重试：只重置当前失败组，保留前面已完成的组；使用明确的返回入口，清理旧速度、站立与跳跃辅助状态，并避免把玩家留在实体砖块内。
- 日版 8-4 的第二根水管（x=1440）：原版目的地命令位于前方 128px（x=1568，区域指针 0x67，第 7 页）。旧导入规则只前看 48px，误用了前一条水下目的地。现在正确送到 x=1850、y=32 的城堡入口；原版 JSON 与 Unity 可编辑资产同步更新。
- 命数耗尽后，结束菜单“再玩一次”从当前作品、当前世界的 `X-1` 开始。例如原版 6-4 → 6-1，日版 J-8-4 → J-8-1。生命、大小、分数、金币和检查点按新一轮重置；通关后的再玩仍从世界 1 开始。猫里奥保持原行为。

未改变关卡地形、敌人、移动速度、伤害或碰撞尺寸。独立原版比对通过：32 个日版关卡、41,661 个主区域地形格一致。8-4 的 JSON 差异仅涉及判定、目的地及对应入口。

## 重点路线

- 原版 4-4：第一段走上层；第二段越过入口台阶后回身落入下层，再通过第二次迷宫判定。无需打通或删除砖块。
- 原版 7-4：连续经过全部七段动态城堡路线。
- 原版 8-4：隐藏砖块、高处进管、水下横向出口、最终库巴及通关结局均在同一条回放内完成。
- 日版 3-4：四个判定脚底高度依次为 0、0、112、128。
- 日版 6-4：四个判定脚底高度依次为 0、128、0、0；包含窄台阶二次起跳与下层入口。
- 日版 8-4：第一根水管 → 水下火棒通道 → 返回城堡 → 修正后的第二根水管 → 后段下层判定 → 回身上高台跨长火棒 → 低顶长坑 → 横向出口 → 避开回退水管 → 两处库巴区域 → 最终斧头和结局。

## 回归与边界

最终全项目回归 **6,020 项通过、0 失败**；Toy C# 输入／菜单 **280 项通过**；网页输入与事件适配 **59 项通过**。Unity YAML／GUID 引用检查通过。结果见 [summary.txt](summary.txt)、[results.json](results.json)、[toy-input-checks.txt](toy-input-checks.txt)。

[focused.txt](CastleTraversal/focused.txt) 包含 436 项迷宫／重开检查：64 个普通关卡的结束菜单重开、通关后重玩、猫里奥例外、大小马里奥的迷宫回退落点，以及修正水管的实际按下进入和落点检查。为隔离局部判定，这些短段检查会定位玩家并暂时屏蔽伤害；它们与上表的无辅助连续通关结果分开计数。

这是 Unity 原生游戏逻辑的自动连续操作验收，不是 16 关手机触控人工通关，也不代表所有错误走法或所有控制设置均已穷举。最终包的构建结果和大小见 [toy-release.md](toy-release.md)、[toy-package.json](toy-package.json)。

## 重放命令

```powershell
& 'D:/Unity/Editors/6000.3.15f1/Editor/Unity.exe' -batchmode -quit -projectPath 'D:/Unity/project/超级马里奥' -executeMethod MarioCastleTraversalValidation.ReplayAll -logFile 'D:/Unity/project/超级马里奥/Validation/toy-castle-replay.log' | Out-Host
& 'D:/Unity/Editors/6000.3.15f1/Editor/Unity.exe' -batchmode -quit -projectPath 'D:/Unity/project/超级马里奥' -executeMethod MarioValidation.Run -logFile 'D:/Unity/project/超级马里奥/Validation/toy-castle-full-validation.log' | Out-Host
& 'D:/Unity/Editors/6000.3.15f1/Editor/Unity.exe' -batchmode -quit -projectPath 'D:/Unity/project/超级马里奥' -executeMethod MarioToyValidation.Run -logFile 'D:/Unity/project/超级马里奥/Validation/toy-castle-input-validation.log' | Out-Host
python Tools/validate-japanese-data.py
node Tools/test-toy-input.cjs
node Tools/test-toy-browser-events.cjs
```

`ReplayAll` 执行 436 项集中检查和 16 关完整回放，失败会抛出异常。全项目既有运行回归和 Toy C# 输入／菜单检查分别在独立 Unity 进程中执行；请等待前一个进程退出，再运行下一个。合并批处理曾在旧截图检查中遇到无效尺寸，最终验收使用独立进程，避免共享渲染状态影响结果。
