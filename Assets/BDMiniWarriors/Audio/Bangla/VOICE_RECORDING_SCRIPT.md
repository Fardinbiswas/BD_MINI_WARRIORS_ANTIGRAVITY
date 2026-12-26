# Bangla Voice Recording Script (Offline Bundled Audio)

The development Windows machine has no Bengali TTS voice installed (`en-US` only), so **no fake Bangla voice audio** was fabricated.
To complete native offline Bangla voice playback without internet TTS, record these 10 short clips in mono 16-bit WAV (22.05 kHz or 44.1 kHz) and place them inside:
`Assets/BDMiniWarriors/Resources/Voice/Bangla/`

| Filename | Spoken Bangla Line | Trigger |
|---|---|---|
| `VO_BN_EnemyAhead.wav` | শত্রু সামনে! | First enemy detection |
| `VO_BN_OutOfAmmo.wav` | গুলি শেষ! | Magazine & reserve empty |
| `VO_BN_GrenadeWatchOut.wav` | গ্রেনেড থেকে সাবধান! | Incoming grenade warning |
| `VO_BN_EnemyBehind.wav` | পিছনে শত্রু! | Hit taken from rear |
| `VO_BN_WellPlayed.wav` | দারুণ খেলেছ! | Kill / pickup highlight |
| `VO_BN_WeWon.wav` | আমরা জিতে গেছি! | Match victory |
| `VO_BN_StartAgain.wav` | আবার লড়াই শুরু করো! | Respawn / rematch |
| `VO_BN_DoubleKill.wav` | ডাবল কিল! | Rapid multi-kill |
| `VO_BN_MatchStart.wav` | লড়াই শুরু! | Match start countdown complete |
| `VO_BN_MatchLost.wav` | এই রাউন্ড হেরেছ, আবার চেষ্টা করো! | Match defeat |

Note: On-screen Bangla subtitles are already wired and active in `GameplaySceneController` and `LocalizationCatalog` regardless of whether audio clips are present.
For proper Bengali conjunct/diacritic rendering on Android, download **Noto Sans Bengali Regular** (SIL Open Font License 1.1) and place it at:
`Assets/BDMiniWarriors/Resources/Fonts/NotoSansBengali-Regular.ttf`
