<h1 align="center"><a href="https://github.com/MoyuLabs"><img src="docs/moyulabs.png" width="100%" alt="摸鱼实验室 · 摸鱼小票机 FishSlip ｜ 忙完一阵，给自己开张小票。"></a></h1>

<p align="center">
  <strong><a href="https://github.com/MoyuLabs/FishSlip/releases/latest/download/FishSlip.exe">↓ 下载 FishSlip.exe</a></strong>　·　<a href="https://github.com/MoyuLabs/FishSlip/releases/latest">版本说明与校验文件</a>　·　<a href="https://github.com/MoyuLabs/FishSlip/issues">反馈问题</a>
  <br>
  <sub>Windows 10 / 11　 ·　 免费免安装　 ·　 离线运行　 ·　 无广告</sub>
</p>

敲键盘、点鼠标，像素小鱼跟着甩尾巴，纸条一点点从桌面小票机里滑出来。忙完一段，点一下 **撕下小票**，看看自己今天是「带薪潜水员」还是「赛博八爪鱼」。

![一台薄荷绿的像素小票机，分别显示键盘敲击和鼠标点击次数](docs/banner.png)

<p align="center">
  <a href="#开一张小票">开一张小票</a>　·　<a href="#隐私">隐私</a>　·　<a href="#从源码构建">从源码构建</a>
</p>

## 开一张小票

从 [Releases](https://github.com/MoyuLabs/FishSlip/releases/latest) 下载 `FishSlip.exe`，双击启动。需要 .NET Framework 4.8，建议使用带中文字体的系统。程序未经商业代码签名，可以在发布页核对 SHA-256，也可以用下方命令自行编译。

1. 在其他应用里打字或点鼠标。首次操作开始计时，键盘和鼠标分别计数。
2. 点橙色的「撕下小票」。新一张从零开始，小鱼也会换颜色。
3. 在预览里复制图片，或保存成 960 × 1386 的 PNG。关掉预览后，可以从菜单重新打开上一张。

| 操作 | 效果 |
| --- | --- |
| 拖动机身 | 把小票机放到顺手的位置 |
| 双击机身 | 收起纸条，只看键盘和鼠标次数。再双击展开 |
| 黄色按钮 | 暂停或继续计数和计时 |
| 右键或点菜单 | 切换置顶、查看上一张、隐藏或退出 |
| 单击托盘里的小鱼 | 找回隐藏的窗口 |

## 计数规则

- **键盘**每松开一个键算一次，长按松开算一次，包含修饰键。「键盘 / 分钟」只计算键盘速度，不满一分钟显示实际敲击次数。
- **鼠标**按下左、右、中键或两个侧键中的任意一个算一次。双击算两次，拖拽只算起始按下那一次。移动、滚轮滚动、点击小票机机身、菜单和预览窗口都不计入。
- 两项相加决定出纸进度和称号。隐藏后依旧计数。暂停会同时暂停计时和两项统计，撕票会一起清零。时长包含发呆的时间。

## 隐私

程序使用 Windows Raw Input，在本地判断键盘松开和鼠标按下事件。点击时临时用位置判断是否点中了程序自己的窗口，不保存坐标或鼠标轨迹，不解析键码、文字或窗口标题。暂停时取消键盘和鼠标注册，继续时重新注册。

没有网络请求、遥测或自动上传。当前统计和上一张小票留在内存中，退出即清空。只有点「复制图片」或「保存 PNG」才会把小票写入剪贴板或文件。分享前请留意小票上的日期和时间。

## 从源码构建

使用 64 位 Windows、PowerShell 和 .NET Framework 4.8。无需安装第三方包。在仓库根目录执行

```powershell
.\build.ps1
```

产物位于 `build\FishSlip.exe`。默认构建会检查计数、暂停、重置、图像导出和输入注册。加上 `-Samples` 可以重新生成图标和预览。可选的 `-TestUI` 会短暂打开测试窗口，并在测试窗口处于前台时模拟 F24 检查计数。测试时请让窗口保持焦点。

- `src/Session.cs` 管理计数、计时、称号和原始输入。
- `src/Art.cs` 绘制机身、像素鱼和小票。
- `src/App.cs` 负责窗口、托盘和出纸动画。
- `src/Windows.cs` 提供图片预览、保存和赞赏页。
- `src/Checks.cs` 包含测试和样例生成代码，正式版不包含测试入口。

## 请作者喝咖啡

喜欢这条小鱼的话，可以在菜单里和它碰个杯。赞赏完全自愿，所有功能免费，未成年人请勿打赏。

<details>
<summary>查看作者的微信赞赏码</summary>

<img src="assets/support.png" alt="微信赞赏码" width="240">

</details>

自行构建时可以移除 `assets/support.png`，碰杯互动仍可使用。赞赏码仅用于支持本项目作者，请勿冒用。

## 灵感

受到 [Clack Clack](https://github.com/Chingyim/Clack-Clack) 键鼠互动玩法启发。小票机、像素鱼、动画和代码均独立制作。

---

<p align="center">
  <strong><a href="https://github.com/MoyuLabs">摸鱼实验室 · 更多桌面玩具</a></strong><br>
  <a href="https://github.com/MoyuLabs/PawPaw">狗狗桌宠 PawPaw</a>　·　<a href="https://github.com/MoyuLabs/FishTank">摸鱼缸 FishTank</a>
</p>
