# BD MINI WARRIORS — Antigravity Workspace Pack

এটি তোমার **BD MINI WARRIORS** গেমের জন্য তৈরি Unity/Antigravity starter workspace। এতে project folder structure, reference images, একবারে পাঠানোর master prompt, technical documents, roadmap এবং কয়েকটি C# data-model starter file আছে।

## কীভাবে ব্যবহার করবে

1. ZIP extract করে `BD_MINI_WARRIORS_ANTIGRAVITY` folder-টি এমন জায়গায় রাখো যেখানে পর্যাপ্ত disk space আছে।
2. Antigravity চালু করে এই পুরো folder-টি Open Project / Open Folder দিয়ে খোলো।
3. `MASTER_PROMPT_ONE_PASTE.txt` ফাইলের সম্পূর্ণ লেখা একবারে Gemini/Antigravity agent-এ paste করো।
4. Agent-কে `README_FIRST_BANGLA.md`, `AGENTS.md` এবং `Documentation/` আগে পড়তে বলার নির্দেশ prompt-এ দেওয়া আছে।
5. Unity Hub-এ Unity 6.7 LTS এবং Android Build Support (Android SDK/NDK Tools + OpenJDK) install করে রাখো। Agent project metadata যাচাই করে প্রয়োজন হলে Unity Editor দিয়ে project bootstrap করবে।
6. Agent প্রথমে Phase 0 inspection/bootstrap, তারপর ধাপে ধাপে gameplay, AI, maps, LAN multiplayer, UI/audio এবং APK build করবে।
7. প্রতিটি milestone শেষে `Documentation/Progress/`-এ report লিখবে এবং Git commit/checkpoint করবে।

## গুরুত্বপূর্ণ সত্যতা

- এই ZIP **সম্পূর্ণ তৈরি/চালু গেম বা APK নয়**; এটি coding-agent-এর জন্য project scaffold ও reference pack। Gameplay systems, Unity scenes, prefabs, import করা production assets এবং final APK Antigravity/Gemini-কে build করতে হবে।
- Reference images হলো visual direction/concept board; এগুলো production-ready sprite sheet, 2D rig, tilemap বা collision-ready level নয়। ছবির ভিতরের ভুল/garbled UI text বা sample folder labels অনুসরণ করবে না।
- Unity project-এ কোনো arbitrary 25 MB/50 MB APK cap দেওয়া হয়নি। প্রয়োজনীয় asset বাদ দিয়ে size কমানো যাবে না। তবে texture/audio compression, batching, pooling ও memory/performance optimization করতে হবে। Device storage/RAM এবং ভবিষ্যতে Play Store distribution rules আলাদা বাস্তব সীমা।
- Local Hotspot মানে ফোনের Settings থেকে একজন player hotspot চালু করবে; game Host/Join LAN connection করবে। Android permission/OS restriction থাকলে game নিজে সব ফোনে hotspot toggle করতে পারবে—এমন প্রতিশ্রুতি দেওয়া হয়নি।
- ৬ জন বলতে **একটি match-এ সর্বোচ্চ ৬ জন human player, host-সহ**। AI bots অতিরিক্ত slot বা human slot প্রতিস্থাপন করবে—এটি lobby setting-এ পরিষ্কারভাবে দেখাতে হবে।

## Project identity

- Display name: **BD MINI WARRIORS**
- Subtitle: **BATTLE OF BANGLADESH**
- Android application ID target: `com.bdmini.warriors`
- Engine target: Unity 6.7 LTS (installed compatible patch)
- Orientation: Landscape
- Gameplay: original 2D side-scrolling arena shooter; classic genre feel, not a copy of protected Mini Militia assets/maps/UI.

## Quick links

- `MASTER_PROMPT_ONE_PASTE.txt` — একবারে পাঠানোর সম্পূর্ণ prompt
- `AGENTS.md` — project-level persistent instructions
- `Documentation/ARCHITECTURE.md` — technical architecture
- `Documentation/LAN_MULTIPLAYER_SPEC.md` — six-player hotspot specification
- `Documentation/ASSET_PIPELINE.md` — art/asset workflow
- `Documentation/ROADMAP.md` — sequential milestone plan
- `Documentation/TEST_MATRIX.md` — testing checklist
- `Assets/BDMiniWarriors/Art/ReferenceOnly/` — generated visual references

**Verified Editor target (19 December 2026):** Unity 6.7 LTS, `6000.7.1f1`. Unity Hub-এ এই version না দেখালে latest Unity 6.7 LTS patch নাও এবং Antigravity-কে `ProjectSettings/ProjectVersion.txt` মিলিয়ে নিতে দাও।
