# 超级马里奥Toy选关版 · 2026-12-12

## 交付与使用

- 上传文件：`Builds/超级马里奥Toy选关版.zip`。不要额外套一层文件夹后再次压缩。
- 作品标题：`超级马里奥Toy选关版`；作品图标：`Builds/超级马里奥Toy选关版-图标.png`（512×512）。网页标题、页眉、Unity 产品名、游戏标题页与本地启动器名称均已统一；像素手柄同步用于页眉、浏览器 favicon、Apple 桌面图标及 Unity 默认应用图标。图标的可复现生成脚本为 `Tools/generate-toy-icon.py`。
- 网页目录：`Builds/Toy`；包含三部作品和现有全部 68 关。
- 本地双击入口：工程根目录 `启动超级马里奥Toy选关版.cmd`。使用 Python 3 在随机空闲端口启动 HTTP 服务并自动打开浏览器；保留启动窗口即可持续试玩。
- 上传至 Toy 发布页后先预览；正式环境建议先用“链接访问”进行 App 真机验收。此任务未上传或发布到 B站。
- 本地预览：`python Tools/serve-toy.py --port 18765`，浏览器打开 `http://127.0.0.1:18765/index.html`。请通过 HTTP 访问，不能直接双击 HTML 用 `file://` 运行。

## 触控操作

检测 Android、iPhone、iPad（含桌面 UA）、移动端或粗指针触控设备后显示手柄；窄屏（宽度 ≤600）及手机尺寸横屏预览（宽度 ≤1024、高度 ≤500）也使用移动布局，避免 Toy 的桌面 UA 模拟器显示电脑 UI。未知 WebView 首次触摸后启用触控布局。普通宽屏桌面不显示手柄。四向键支持按住、滑动换向、斜向与多指操作。方向与跳跃的极短点击会缓存到 Unity 下一帧。

| 控件 | 游戏内 | 菜单内 |
| --- | --- | --- |
| 左／右 | 移动 | 移动焦点／调节设置 |
| 上 | 藤蔓攀爬 | 向上选择 |
| 下 | 蹲下／进入水管 | 向下选择 |
| A | 跳跃／游泳；死亡后立即复活；猫里奥提示继续 | 确认 |
| B | 加速／火焰形态开火；猫里奥为暂停 | 返回／取消 |
| 手机圆形暂停键 | 暂停／继续 | 返回上一级 |
| 电脑顶栏选关 | 打开选关页，可切换三部作品 | 打开／关闭选关 |
| 电脑顶栏暂停 | 暂停／继续 | 返回上一级 |
| 电脑顶栏声音 | 切换静音 | 切换静音 |
| 电脑顶栏全屏 | 浏览器允许时进入／退出整页全屏 | 同左 |

重玩本关、设置、返回标题均通过暂停菜单访问。原键盘和手柄输入继续使用统一的操作层。猫里奥保持原版方向自动加速，所以 B 键改为暂停。

手机界面仅保留游戏画面、方向键、A/B 与暂停键，隐藏页眉、顶栏工具、底部文案、手柄说明及游戏内键盘提示；选关、重开和声音设置从暂停菜单访问。手机采用纯深色背景，青色方向反馈、薄荷 B 键、粉色 A 键保留按压下沉、缩放、提亮与发光。横屏两侧放置手柄，竖屏把手柄移到游戏下方；使用安全区边距与动态视口高度，避免按钮覆盖游戏。旋转、切后台、失焦和触摸取消会清理输入；失焦／后台会暂停游戏。Toy 容器自身的关注、分享等控件由平台管理。

## Toy 打包依据

依据 2026-12-11 阅读的 [官方 Toy 开发者 FAQ](https://www.bilibili.com/opus/1241171666570051585)（页面标注更新至 2026-12-01）：ZIP 根目录必须有 `index.html`；默认总包体上限 50MB；入口 HTML 小于 1MB；Unity 黑屏应排查默认构建压缩。

因此本版本使用 WebGL2、单线程 WASM、未压缩 `.wasm`／`.data`、相对路径和随包资源。无外部 CDN、后台服务或跨域隔离头依赖。ZIP 自身仍正常压缩。关闭 WebGL data caching，避免在更新发布后继续使用旧资源；设置通过 Unity PlayerPrefs 保存，启用自动同步持久目录。浏览器负责画布尺寸和用户手势全屏，WebGL 菜单隐藏 Windows 窗口大小与退出程序项。

## 本轮城堡与重开验收

原版与日版共 **16 座 X-4 城堡**均通过从开局到斧头及下一世界／最终结局的连续输入重放。修复日版迷宫判定坐标、错误路线回退状态和 8-4 第二根水管接错目的地的问题；原版地形保持不变。命数耗尽后“再玩一次”改为从当前世界的 `X-1` 开始，猫里奥保持原行为。逐关结果与复现输入见 [城堡通关验收](castle-audit.md)。

- 全项目回归 **6,020 项、0 失败**；迷宫／重开集中检查 **436 项、0 失败**；Toy C# 输入 **280 项**和网页输入 **59 项**通过。
- WebGL 构建成功，**0 errors / 0 warnings**，日志为 `toy-castle-build.log`，结果为 `toy-build-result.txt`。
- 已覆盖 `Builds/超级马里奥Toy选关版.zip`：**17,852,882 字节**，解压后 **37,518,522 字节**，入口 `index.html` **5,219 字节**。根目录、必需 WASM／数据、大小限制及 ZIP CRC 校验通过。
- ZIP SHA-256：`0fba489b25a09b819e77854dbe33a3243bca7c61bc9270b5949139e143eff376`。完整文件清单见 [toy-package.json](toy-package.json)。

## 此前网页与手机布局验收

此前手机 UI 精简构建成功（0 errors / 0 warnings），JS 输入 21 项、页面事件 38 项，共 **59 项自动检查通过**。此前的 C# 280 项及 Unity YAML／GUID 检查已通过，当时未重复执行。当时 ZIP 为 **17,845,845 字节**，解压文件总量 **37,491,852 字节**；`index.html` 为 5,301 字节。

- Unity 构建结果：`toy-build-result.txt`；手机 UI 版本构建日志：`toy-mobile-build.log`。
- C# 输入映射和既有键盘／手柄／菜单回归：`toy-input-checks.txt`。
- JS 多指所有权、短按缓存：`node Tools/test-toy-input.cjs`。
- 生产页面事件适配：`node Tools/test-toy-browser-events.cjs`，覆盖移动检测、iPad 桌面 UA、按下反馈、三指组合、取消／丢失捕获、旋转清理、后台暂停和猫里奥 B 键。
- 本地 Chromium 已实际启动初代 1-1、日版二代 1-1、猫里奥第 1 关；查看到正常游戏画面并操作移动、跳跃、暂停、选关和菜单。控制台未出现游戏运行错误。
- 此前增量包重新验证了方向键极短点击、A/B 进入设置与返回、暂停菜单选择重玩、默认取消确认框、向右切换确认并重开。修复前极短方向点击可能漏一帧，最终包已保留点击边沿并实际验证焦点移动。
- 此前手机 UI 版本使用普通桌面 UA 的 `/index.html` 检查 375×812、844×390、320×640、568×320，验证 Toy 窄屏预览自动隐藏页眉、页脚、工具栏和游戏内键盘提示；实际通过 A 开始游戏、圆形键暂停、方向键选关、B 返回及进入设置。1280×720 恢复桌面界面，控制台无错误或警告。此前另通过 `/mobile/index.html` 模拟移动 UA；该测试入口不会进入 ZIP。
- 包装脚本校验入口大小、未替换模板、必需 WASM／数据文件、禁止的压缩扩展名、ZIP 根目录、解压后文件总量及 ZIP CRC；精确体积与 SHA-256 见 `toy-package.json`。

没有在登录态的 Toy 正式容器、Android／iOS 实体手机中验收，也没有逐关人工通关，因此不把本地网页验证表述为 B站 App 真机验证。SDK 的沉浸横屏、排行榜、云存档未接入；网页全屏取决于容器是否开放 Fullscreen API，不支持时显示提示并保留正常游玩。发布审核和素材许可沿用项目现有来源说明，见 `ThirdParty/NOTICE.md`；打包附带第三方声明文本。

## 复现构建

Unity 6000.3.15f1，需要 WebGL Build Support：

```powershell
& 'D:\Unity\Editors\6000.3.15f1\Editor\Unity.exe' -batchmode -quit -projectPath 'D:\Unity\project\超级马里奥' -buildTarget WebGL -executeMethod MarioToyBuild.Build -logFile 'D:\Unity\project\超级马里奥\Validation\toy-build-final.log'
& 'D:\Unity\Editors\6000.3.15f1\Editor\Unity.exe' -batchmode -projectPath 'D:\Unity\project\超级马里奥' -executeMethod MarioToyValidation.Run -logFile 'D:\Unity\project\超级马里奥\Validation\toy-validation.log'
node Tools/test-toy-input.cjs
node Tools/test-toy-browser-events.cjs
python Tools/package-toy.py
```

也可在 Unity 菜单运行 **Mario → Build Bilibili Toy WebGL**，等待成功后运行打包脚本。

本轮已覆盖同名 ZIP；手机仅显示游戏与必要触控按钮，桌面标题、手柄图标及工具栏保留。未进行 B站 App 真机验收。

手机长按反馈补充：触控区以非 passive 的 touchstart / touchmove 取消浏览器默认手势，禁用系统长按浮层、选字和拖拽，移除暂停键 title。游戏输入仍由 Pointer Events 负责。59 项 JS 检查通过，本地浏览器确认长按 A 与方向键正常、无控制台错误。此更新仅同步网页模板到现有 WebGL 构建并重新打包，未重新编译 Unity。短促震动疑似 WebView 原生长按触感，尚未在反馈问题的实体手机上确认消除；宿主 App 自行产生的触感无法保证由网页关闭。

A/B 布局调整：交换两键的纵向偏移，B 位于左上、A 位于右下，横向位置、大小、输入映射与按压反馈不变。375×812 竖屏与 844×390 横屏预览已核对；59 项输入检查通过。网页 CSS 已同步到构建目录，同名 ZIP 已覆盖。
