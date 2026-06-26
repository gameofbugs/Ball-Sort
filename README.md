# 🎨 Bubble Sort — Sort the Balls. Beat the Clock.

> **Sort colored balls into tubes, clear all 30+ levels, and race the timer to top the leaderboard.**

![Platform](https://img.shields.io/badge/Platform-Android-3DDC84?style=flat&logo=android&logoColor=white)
![Engine](https://img.shields.io/badge/Engine-Unity-000000?style=flat&logo=unity&logoColor=white)
![Language](https://img.shields.io/badge/Language-C%23-239120?style=flat&logo=csharp&logoColor=white)
![Status](https://img.shields.io/badge/Status-Shipped-brightgreen?style=flat)
![Levels](https://img.shields.io/badge/Levels-30+-blue?style=flat)

---

## 🎮 Play It

<!-- Add your itch.io link here once uploaded -->
[![Play on itch.io](https://img.shields.io/badge/Play_on-itch.io-FA5C5C?style=flat&logo=itch.io&logoColor=white)](https://gameofbugsofficial.itch.io/bubblesort)

---

## 📖 About

Bubble Sort is a colorful puzzle game where the goal is simple — sort the balls by color. Don't let the calm look fool you. Each level brings a fresh challenge, and only sharp minds and quick thinking will make it through.

30+ handcrafted levels to test your logic and patience, plus a time-based leaderboard to prove your speed. Perfect for puzzle lovers who enjoy both strategy and competition.

---

## 🔹 Features

- **🎨 Satisfying Sorting Gameplay** — tap to move balls between tubes, sort all colors to complete the level
- **🧩 30+ Handcrafted Levels** — each one introduces new tricks and tube configurations to keep you thinking
- **⏱️ Time-Based Leaderboard** — race against the clock and climb the rankings
- **🚀 Casual Yet Competitive** — relaxing to play casually, intense if you're chasing leaderboard times

---

## 🕹️ How to Play

- Tap a tube to select it, tap another to move the top ball
- You can only stack a ball on a matching color or an empty tube
- Sort all colors to complete the level
- Play fast to earn a top leaderboard score

---

## 🔧 What I Built

- **30+ Level System** — handcrafted level data defining tube count, ball count, and color distribution per level; levels unlock sequentially as the player progresses
- **Sorting Validation Logic** — win condition checks after every move whether all tubes contain a single sorted color or are empty
- **Move System** — tap-to-select and tap-to-place input with validation rules (can only place matching color or onto empty tube), illegal moves rejected with visual feedback
- **Timer & Leaderboard** — session timer runs per level, best completion times saved with PlayerPrefs and displayed on the leaderboard screen
- **Level Progression** — completed levels unlock the next, with level select screen showing completion status

---

## 🧠 What I Learned

- **Puzzle game state management** — tracking tube states, validating moves, and detecting win conditions cleanly without spaghetti logic
- **Handcrafting 30+ levels** — balancing difficulty across levels required thinking about color count, tube count, and starting configurations as design levers
- **Designing for two audiences** — casual players who want to solve at their own pace, and competitive players chasing leaderboard times; the same core loop serves both

---

## ⚙️ Tech

| Tool | Use |
|------|-----|
| Unity | Game engine |
| C# | All game logic |
| PlayerPrefs | Level progress + leaderboard times |

---

## 🚀 Run Locally

1. Clone: `git clone https://github.com/gameofbugs/Ball-Sort`
2. Open in Unity Hub
3. Open the main scene and press Play

---

## 👤 About

Built solo by **Manoj S** — one of 7 shipped Android Unity games.
More projects: [gameofbugsofficial.itch.io](https://gameofbugsofficial.itch.io)
