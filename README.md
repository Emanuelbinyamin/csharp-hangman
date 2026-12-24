<div align="center">

# 🕹️ csharp-hangman

### Retro Unicode Pixel-Art Console Guessing Game

![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Console](https://img.shields.io/badge/App_Type-Windows_Console_Exe-000080?style=for-the-badge&logo=windowsterminal&logoColor=white)
![C#](https://img.shields.io/badge/Language-C%23-008000?style=for-the-badge&logo=csharp&logoColor=white)
![Renderer](https://img.shields.io/badge/Graphics-Unicode_%E2%96%88%E2%96%88_Pixel_Art-800080?style=for-the-badge)
![Lives](https://img.shields.io/badge/Max_Errors-5_Wrong_Guesses-FF0000?style=for-the-badge)
![Dependencies](https://img.shields.io/badge/NuGet_Packages-0-808080?style=for-the-badge)

**Zero external packages. A Windows Console game rendered with hand-positioned `██` (`\u2588\u2588`) double-block pixel art, multi-color `ConsoleColor` sprites, a cascading color win screen, and an 11-frame animated defeat sequence.**

</div>

---

## 🎨 Console Palette & Pixel-Art Layout

![Background Gray](https://img.shields.io/badge/Console_BG-Gray-C0C0C0?style=flat-square)
![Gallows DarkBlue](https://img.shields.io/badge/Gallows-DarkBlue-000080?style=flat-square)
![Prompts DarkYellow](https://img.shields.io/badge/Input-DarkYellow-808000?style=flat-square)
![Body DarkGray](https://img.shields.io/badge/Body-DarkGray-808080?style=flat-square)
![Head Green](https://img.shields.io/badge/Top_Head-Green-008000?style=flat-square)
![Face White](https://img.shields.io/badge/Eyes_%26_Jaw-White-FFFFFF?style=flat-square)
![Mouth Red](https://img.shields.io/badge/Mouth-Red-FF0000?style=flat-square)
![Defeat Yellow](https://img.shields.io/badge/Anim_Beat-Yellow-FFFF00?style=flat-square)
![Defeat DarkMagenta](https://img.shields.io/badge/Anim_Base-DarkMagenta-800080?style=flat-square)

```text
  ██████████████████████████████████
  ██                            ██
  ██                        ██████████████
  ██                           ██████
  ██                         ██  ██  ██
  ██                        ████████████
  ██                         ██  ██  ██
  ██                           ██████
  ██                         ██  ██  ██
  ██                       ██    ██    ██
  ██                             ██
  ██                            ████
  ██                          ██    ██
  ████                      ██        ██
  ████
  ██████████████████████████████████
                                                  (Window: 70 × 50)
  > Input line fixed at cursor (0, 34)
```

*(Rendered live using `const string PIXEL = "\u2588\u2588"` and `Console.SetCursorPosition`.)*

---

## 🔄 How the Game Actually Plays

Despite the repository name, the shipped build is an **exact secret-name guessing challenge** rather than letter-by-letter Hangman (an opening Hebrew comment notes the original goal of guessing individual letters):

```mermaid
stateDiagram-v2
    [*] --> Setup: SetWindowSize(70, 50) · Gray BG · Title "insert information please"
    Setup --> Gallows: Enter 4 secret names -> Clear screen -> Draw WithColumn()
    Gallows --> Guess: ReadLine() at cursor (0, 34)
    Guess --> Win: Exact match with any of the 4 names
    Guess --> Miss: Matches none (nOfTimes + 1)
    Miss --> Guess: Draw sprite step (1..4)
    Miss --> Defeat: nOfTimes == 5 -> EQUAL5()
    Win --> [*]: Title "Cool stuff" -> Rainbow block cascade (15 ms) -> ReadKey()
    Defeat --> [*]: 11-frame animated countdown (10 -> 0.loser!) -> Clear
```

---

## 🖼️ Error-by-Error Sprite Progression

| Wrong Guesses | Method(s) Called | ConsoleColor Used | What Gets Drawn |
| :---: | :--- | :--- | :--- |
| `0` (Start) | `WithColumn()` | `DarkBlue` | Top horizontal bar (18 blocks), rope drop (`y = 1..2`), crossbeam (`y = 3`), vertical pillar (`y = 1..25`), 7-row thick base, and 18-block floor |
| `1` | `Head()`, `Headcolomn()` | `Green`, `White`, `Red`, `DarkGray` | Pixel-art head (`y = 4..9`: green brow, white eyes/cheeks/lower jaw, red center mouth) and 12-row spine (`y = 10..21`) |
| `2` | `ArmLeft()` | `DarkGray` | Raised diagonal left arm (`8` blocks from `(32, 15)` up-left) |
| `3` | `ArmRight()` | `DarkGray` | Raised diagonal right arm (`8` blocks from `(32, 15)` up-right) |
| `4` | `LegRight()` | `DarkGray` | Diagonal right leg (`8` blocks from `(32, 22)` down-right) |
| `5` (Defeat) | `EQUAL5()` | `DarkMagenta`, `Yellow`, `Magenta`, `White` | **11-frame animation (`400 ms`/frame)**: toggles arms down (`ArmLeft2`/`ArmRight2`) ⇄ up (`ArmLeft`/`ArmRight`), adds both legs (`LegLeft` + `LegRight`), and counts `10.you are-` down to `0.loser!` at `(0, 40)` |

---

## 🏆 Win & Defeat Sequences

* **Win Cascade (`Main`, `else` branch):**
  * Resets `nOfTimes = 0`, clears the console, and switches `Console.Title` to **`"Cool stuff"`**.
  * Prints rows of spaced `PIXEL` blocks sweeping `(ConsoleColor)k` and `(ConsoleColor)k + 1` with `Thread.Sleep(15)`, then pauses `2000 ms` and waits for `Console.ReadKey()`.
* **Defeat Animation (`EQUAL5()`):**
  * Switches `Console.Title` to **`"Cool stuff"`**.
  * Loops `f = 0..10` (`400 ms` per frame), clearing the screen between frames so the figure flaps its arms in alternating `DarkMagenta` (`(ConsoleColor)5`) and `Yellow` (every 4th frame, `f % 4 == 0`) while the gallows (`DarkBlue`), head, and spine redraw each beat.

---

## 🚀 Build & Run (Windows)

Targets **.NET Framework 4.7.2** and calls `Console.SetWindowSize(70, 50)`, so build and run it on Windows:

1. **Visual Studio:** Open `c#hangedmanDone.sln` and press **F5**.
2. **Developer Command Prompt for VS:**
   ```cmd
   git clone [https://github.com/Emanuelbinyamin/csharp-hangman.git](https://github.com/Emanuelbinyamin/csharp-hangman.git)
   cd csharp-hangman
   msbuild c#hangedmanDone.sln /p:Configuration=Release
   bin\Release\c#hangedmanDone.exe
   ```

When launched, enter **4 secret names** (Player 1), let the screen clear, then try to type any one of the 4 names exactly before reaching **5 wrong guesses**.

---

## 📂 Project Structure

```text
csharp-hangman/
├── Program.cs                  # Game loop, pixel-art sprites, win cascade & EQUAL5()
├── App.config                  # .NET Framework v4.7.2 runtime config
├── c#hangedmanDone.csproj      # Exe project (AssemblyName: c#hangedmanDone)
├── c#hangedmanDone.sln         # Visual Studio solution
└── Properties/
    └── AssemblyInfo.cs         # Assembly metadata
```

---

<details>
<summary><b>🛠️ Technical Notes & Known Quirks</b></summary>

> [!NOTE]
> * **Skipped limb during gameplay:** `LegLeft()` is implemented in `Program.cs` and drawn in every frame of the `EQUAL5()` defeat animation, but is not called during wrong-guess step `4` (only `LegRight()` is drawn).
> * **Unused helpers & imports:** Method `comment(int nOfTimes)` (which prints `"hhhhh"` and `$"lost somthing!   {nOfTimes}"`) is never called, and `using System.Runtime.CompilerServices;` / `using System.Xml.Linq;` are unused imports.
> * **Head color carry-over:** On row `y = 6` of `Head()`, the last iteration (`j == 6`) leaves `Console.ForegroundColor` set to `White` before row `y = 7` begins, giving the lower face its white band above the red mouth (`y = 8`).
> * **Post-win loop state:** After `Console.ReadKey()` in the win branch, execution stays inside `while (nOfTimes != 5)` without clearing `countgh` or breaking out — and the cascade loop itself mutates its outer bound `sumc` inside the inner `j` loop (`//countless-my idea all of it.`), which can expand the loop past the console buffer height if `10 + m` overflows it.
> * **Namespace vs. project name:** `Program.cs` uses `namespace Hangman`, while `c#hangedmanDone.csproj` defines `RootNamespace` as `c_hangedmanDone`.

</details>

---

<div align="center">

<sub>Solution: `c#hangedmanDone.sln` · Namespace: `Hangman` · Target: `.NET Framework 4.7.2`</sub>

</div>
