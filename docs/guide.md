# Real Steel Reborn · Setup and troubleshooting

[Download the Windows ZIP](https://github.com/dantemorrigan/real_steel_reborn/releases/latest/download/Real-Steel-Reborn-Windows-x64.zip) · [Full controls](https://github.com/dantemorrigan/real_steel_reborn#controls)

## Finding the game

Select your own Xbox 360 Live Arcade package from `584111E0/000D0000`. The picker checks the package header, content type and title ID. It does not verify ownership or the integrity of the full package. Extract ZIP or 7z archives first. A disc image, extracted XEX, PlayStation package, update or DLC is not a supported base file.

The launcher remembers the path in `local-game.txt` beside the executable. You can delete that text file or hold Shift while starting the launcher to reselect your file. Only the following local folders are searched automatically if the saved path is unavailable.

- `Game/`
- `Xenia/content/0000000000000000/584111E0/000D0000/`
- `Xenia/content/584111E0/000D0000/`

## First run

1. Extract the entire ZIP to its own writable folder. Keep it separate from existing Xenia installations. The release executable is unsigned.
2. Choose the base game. The first setup retrieves the official emulator archive from GitHub over HTTPS. It does not upload the game file, its path or your save.
3. Choose **Create Profile** in Xenia. Use a short name starting with a letter. Create the profile and confirm you are signed in locally. Close Xenia to let Reborn start the game.
4. If Xenia opens without a prompt, use the **Profile** menu to create or sign into a local profile. If needed, open `Xenia/xenia_canary.exe` directly, sign in and close it before starting Reborn.

The setup only writes the preset if no Xenia configuration exists. Reborn checks the pinned executable before starting it. Xenia may manage its own caches, profile and settings under the portable directory.

## Offline setup

On a connected computer, get **xenia_canary_windows.7z** from [Xenia Canary 9090088](https://github.com/xenia-canary/xenia-canary/releases/tag/9090088). Place that file beside Reborn. Windows tar extracts the verified archive on first setup. If your version of tar lacks 7z support, use a trusted extractor to put **xenia_canary.exe** and **LICENSE** in the **Xenia** folder beside Reborn. Run Reborn to finish setup.

| File | SHA-256 |
| --- | --- |
| xenia_canary_windows.7z | `cdf76e3ed3a50b8d3fc0033b6e29a93b53bcf976432440cc559e4b0fe0352ec1` |
| xenia_canary.exe | `0eae339af5fb0258cdde7b9ecced631ad69ad6ef835dbfadca48d5e34c9d8bd4` |

If the check fails, verify the release tag and compare hashes with PowerShell using `Get-FileHash .\xenia_canary_windows.7z`. Reborn expects that exact version. Keep other Xenia versions in separate folders.

## Updates, DLC and saves

For Xbox 360 content packages you have the right to use, start the bundled setup's **Xenia/xenia_canary.exe** directly. Choose **File → Install Content** for compatible add-ons and title updates. Close Xenia before launching Reborn.

Already extracted Xenia content belongs under `Xenia/content/0000000000000000/584111E0/`. Use `000B0000/<package>/` for the title update and `00000002/<package>/` for DLC. Keep each package folder intact. Back up existing files before merging. Leave profile data out of the shared content folder.

Back up **Xenia/content** and **Xenia/xenia-canary.config.toml** with Xenia closed. To update Reborn, replace only the launcher and its guides. To uninstall, first move any games and saves you want to keep out of the folder.

An existing license, progress and DLC do not transfer through this launcher. A trial screen, missing content or locked items may depend on your package, original licenses, save or emulator compatibility. Reborn does not change license settings. Online services are outside the scope of this project.

## Display and input

- **Lower frame rate:** Close Xenia. Set both `draw_resolution_scale_x` and `draw_resolution_scale_y` in `Xenia/xenia-canary.config.toml` to `2` for 1440p or `1` for 720p.
- **Screen tearing:** Check that `vsync = true`, `framerate_limit = 60` and `d3d12_allow_variable_refresh_rate_and_tearing = false`.
- **TV output:** A 4K render can be downscaled by a mirrored desktop. Check Windows display settings for the TV's actual desktop resolution and refresh rate.
- **Controller unavailable:** Connect an XInput-compatible controller before opening the game. Slot one determines keyboard assignment. The launcher does not install remapping drivers.
- **Mouse:** Buttons act like gamepad inputs. Use the arrow keys for menu navigation.
- **No sound:** Select the desired HDMI or speaker output in Windows before launching. Reborn does not change system volume or output.

## Build from source

On Windows x64 with .NET Framework 4.8 and its C# compiler installed, run the following from the checkout root in PowerShell.

```powershell
.\build.ps1
```

The app is written to `dist/Real Steel Reborn.exe`. The icon, banner and default preset are embedded. There are no external NuGet packages. To run the setup checks, build with `.\build.ps1 -Test` and call `.\dist\Checks.exe .\dist\new-test-folder` with a fresh folder. An optional second argument points to your own XBLA file for local format validation. The checks briefly display the form and fetch the official emulator. They do not launch the game.

## Credits

Real Steel Reborn is a community launcher by [dantemorrigan](https://github.com/dantemorrigan). The fist insignia and wordmark were created for this project with OpenAI ImageGen. They are unofficial artwork.

[Xenia Canary](https://github.com/xenia-canary/xenia-canary) is developed separately by its contributors. The official binary is downloaded directly from its release page during setup. The [upstream license](https://github.com/xenia-canary/xenia-canary/blob/9090088/LICENSE) is retained alongside it. No game files, original game artwork, DLC or third-party profiles are redistributed in this release.
