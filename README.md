<div align="center">
  <img src="art/real-steel-reborn.png" alt="Real Steel Reborn" width="100%">
  <p><strong>Robot boxing on Windows. One launcher, two players, one TV.</strong></p>
  <p>
    <a href="https://github.com/dantemorrigan/real_steel_reborn/releases/latest/download/Real-Steel-Reborn-Windows-x64.zip"><img src="https://img.shields.io/badge/Download_for_Windows_x64-FF592B?style=for-the-badge&logo=github&logoColor=101A1C" alt="Download for Windows x64"></a>
    <a href="https://github.com/dantemorrigan/real_steel_reborn/releases/latest"><img src="https://img.shields.io/badge/Release_notes-17363B?style=for-the-badge" alt="Release notes"></a>
  </p>
  <p><a href="#start-playing">Quick start</a>  ·  <a href="#play-together">Local multiplayer</a>  ·  <a href="#controls">Controls</a>  ·  <a href="docs/guide.md">Setup &amp; fixes</a></p>
</div>

**Real Steel Reborn** is an unofficial launcher for the Xbox 360 edition of *Real Steel*. It sets up a portable copy of Xenia Canary, applies a 4K rendering preset with a 60 FPS target, and assigns the keyboard to the right player when you start the game.

> **Bring your own game.** You need a legally obtained Xbox 360 **XBLA base game package**, title ID `584111E0`. This project contains no game, DLC, title update, account, save or unlock data. Your game stays on your PC.

## Start playing

Use Windows 10 or 11 x64, a CPU with AVX, a Direct3D 12 GPU and the [Microsoft Visual C++ x64 runtime](https://aka.ms/vs/17/release/vc_redist.x64.exe). The 4K preset needs more GPU power than Xenia's [minimum requirements](https://github.com/xenia-canary/xenia-canary/wiki/Quickstart#system-requirements).

1. **[Download the Windows ZIP](https://github.com/dantemorrigan/real_steel_reborn/releases/latest/download/Real-Steel-Reborn-Windows-x64.zip)** and extract it to a writable folder. Open **Real Steel Reborn.exe**.
2. **Choose file…** Select the game file inside `584111E0\000D0000`. It often has a long name with no extension. Click **Set up Xenia**. The launcher downloads [Canary 9090088](https://github.com/xenia-canary/xenia-canary/releases/tag/9090088) from GitHub and verifies the download.
3. In Xenia choose **Create Profile**, enter a local name and click **Create**. Close the Xenia window. Reborn starts the game in full screen.

Next time, open **Real Steel Reborn.exe** to play. Hold **Shift** while opening it to choose a different game file. You can also place your package in a `Game` folder beside the launcher.

<details>
<summary>See the first-run window</summary>
<br>
<img src="docs/setup.png" alt="Real Steel Reborn setup with Choose file and the Xenia setup action" width="630">
</details>

## Play together

Connect controllers **before launch**. Open **Match Modes → Multiplayer**. Press **Start** on the Xbox controller and **Enter** or **P** on the keyboard to join.

| Connected at startup | Player 1 | Player 2 |
| --- | --- | --- |
| No Xbox controller | Keyboard and mouse | — |
| One Xbox controller in slot 1 | Controller | Keyboard and mouse |
| Two Xbox controllers | Controller 1 | Controller 2 |

Reopen Reborn after changing controllers. The launcher uses XInput. The game still shows Xbox button prompts.

## Controls

| Action | Keyboard and mouse | Xbox |
| --- | --- | --- |
| Move | **W A S D** | Left stick |
| Start / pause | **Enter** or **P** | Start |
| Confirm / heavy left | **Left click**, E or J | A |
| Back / heavy right | **Right click**, Q or K | B |
| Light left / right | **R / F**, Mouse 4 / 5 or U / I | X / Y |
| Guard / low guard | **Space** / **S + Space** | RT / Down + RT |
| Sway | **Ctrl + direction** | LT + direction |
| Dodge | **C + direction** | LB + direction |
| Tech move | **Shift + punch** or middle button + punch | RB + punch |
| Menu selection / taunts | **Arrow keys** | D-pad |

**F11** toggles full screen. **F12** captures a frame. For a clean exit, wait for saving to finish and select **Return to Game Library → OK** in the main menu.

## Picture and performance

The default preset renders at 3× per axis, producing **3840 × 2160** from a 720p frame. VSync is on and the Direct3D 12 tearing option is off. Your Windows display settings stay unchanged. For native 4K on a TV, set its desktop to 3840 × 2160 at 60 Hz or higher.

The underlying preset was used for CPU fights and local multiplayer on an RTX 3080. Performance depends on your hardware. See the [guide](docs/guide.md) for lighter graphics settings, offline installation, add-ons and save backups.

---

[Build from source](docs/guide.md#build-from-source) · [Project status](ROADMAP.md) · [Report an issue](https://github.com/dantemorrigan/real_steel_reborn/issues)

This independent fan project is unaffiliated with the game's rights holders, Microsoft and the Xenia project. All trademarks belong to their respective owners. The launcher uses original project artwork. See [credits](docs/guide.md#credits).
