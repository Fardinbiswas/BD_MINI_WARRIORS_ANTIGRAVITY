# Scene creation order

Create real Unity scenes through the Editor or supported Unity CLI, not blank text files:
1. Boot
2. MainMenu
3. Gameplay (vertical-slice test map first)
4. CharacterSelect
5. LanLobby
6. Results
7. Training (optional)

After creating scenes, add them to Build Profiles/Build Settings in the correct order. Keep all runtime systems and references validated; avoid missing script components.
