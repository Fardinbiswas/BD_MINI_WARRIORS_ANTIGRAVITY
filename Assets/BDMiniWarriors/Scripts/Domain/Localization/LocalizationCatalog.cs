using System.Collections.Generic;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Domain.Localization
{
    public sealed class LocalizedEntry
    {
        public string Key;
        public string English;
        public string Bangla;
    }

    /// <summary>Complete offline Bangla + English localization catalog using stable keys.</summary>
    public static class LocalizationCatalog
    {
        private static readonly Dictionary<string, LocalizedEntry> _entries = BuildEntries();

        public static int KeyCount { get { return _entries.Count; } }

        public static IEnumerable<LocalizedEntry> GetAllEntries()
        {
            return _entries.Values;
        }

        public static bool HasKey(string key)
        {
            return !string.IsNullOrEmpty(key) && _entries.ContainsKey(key);
        }

        public static string Get(string key, GameLanguage language)
        {
            if (string.IsNullOrEmpty(key)) return "";
            LocalizedEntry entry;
            if (!_entries.TryGetValue(key, out entry)) return key;
            return language == GameLanguage.Bangla ? entry.Bangla : entry.English;
        }

        private static void Add(Dictionary<string, LocalizedEntry> d, string key, string en, string bn)
        {
            d[key] = new LocalizedEntry { Key = key, English = en, Bangla = bn };
        }

        private static Dictionary<string, LocalizedEntry> BuildEntries()
        {
            Dictionary<string, LocalizedEntry> d = new Dictionary<string, LocalizedEntry>();

            // Identity
            Add(d, "game.title", "BD MINI WARRIORS", "BD MINI WARRIORS");
            Add(d, "game.subtitle", "BATTLE OF BANGLADESH", "বাংলাদেশের যুদ্ধ");
            Add(d, "game.tagline", "Play Together • Fight for Bangladesh", "একসাথে খেলো • বাংলাদেশের জন্য লড়ো");

            // Main Menu
            Add(d, "menu.play", "Play", "খেলুন");
            Add(d, "menu.fight_mode", "Fight Mode (vs AI)", "ফাইট মোড (বনাম AI)");
            Add(d, "menu.lan_hotspot", "Local Hotspot / LAN (6 Players)", "লোকাল হটস্পট / LAN (৬ জন)");
            Add(d, "menu.training", "Training Arena", "প্রশিক্ষণ মাঠ");
            Add(d, "menu.characters", "Characters", "চরিত্রসমূহ");
            Add(d, "menu.maps", "Bangladesh Maps", "বাংলাদেশের ম্যাপ");
            Add(d, "menu.weapons", "Armory", "অস্ত্রাগার");
            Add(d, "menu.settings", "Settings", "সেটিংস");
            Add(d, "menu.profile", "Profile", "প্রোফাইল");
            Add(d, "menu.exit", "Exit", "প্রস্থান");

            // Modes & Difficulty
            Add(d, "mode.offline_fight", "Offline Fight Mode", "অফলাইন ফাইট মোড");
            Add(d, "mode.lan_ffa", "Free For All (LAN)", "ফ্রি ফর অল (LAN)");
            Add(d, "mode.lan_tdm", "Team Deathmatch (LAN)", "টিম ডেথম্যাচ (LAN)");
            Add(d, "diff.easy", "Easy", "সহজ");
            Add(d, "diff.normal", "Normal", "মাঝারি");
            Add(d, "diff.hard", "Hard", "কঠিন");
            Add(d, "diff.extreme", "Extreme", "চরম");

            // Characters (exact 9 roster)
            Add(d, "char.header", "Select Warrior (9)", "যোদ্ধা নির্বাচন করুন (৯ জন)");
            Add(d, "char.male", "Male Warriors", "পুরুষ যোদ্ধা");
            Add(d, "char.female", "Female Warriors", "নারী যোদ্ধা");
            Add(d, "char.locked", "Locked", "লক করা");
            Add(d, "char.unlock", "Unlock", "আনলক করুন");
            Add(d, "char.equipped", "Selected", "নির্বাচিত");
            Add(d, "char.Fardin", "Fardin", "ফারদিন");
            Add(d, "char.Nakib", "Nakib", "নাকিব");
            Add(d, "char.Apurba", "Apurba", "অপূর্ব");
            Add(d, "char.Riddhi", "Riddhi", "ঋদ্ধি");
            Add(d, "char.Afifa", "Afifa", "আফিফা");
            Add(d, "char.Riya", "Riya", "রিয়া");
            Add(d, "char.Raka", "Raka", "রাকা");
            Add(d, "char.Sharmila", "Sharmila", "শর্মিলা");
            Add(d, "char.Arisha", "Arisha", "আরিশা");

            // Maps (exact 8 Bangladesh maps)
            Add(d, "map.header", "8 Unique Bangladesh Maps", "বাংলাদেশের ৮টি ভিন্ন ম্যাপ");
            Add(d, "map.Dhaka", "Dhaka", "ঢাকা");
            Add(d, "map.Faridpur", "Faridpur", "ফরিদপুর");
            Add(d, "map.Rajbari", "Rajbari", "রাজবাড়ী");
            Add(d, "map.Rangamati", "Rangamati", "রাঙামাটি");
            Add(d, "map.Gazipur", "Gazipur", "গাজীপুর");
            Add(d, "map.Chittagong", "Chittagong", "চট্টগ্রাম");
            Add(d, "map.Rangpur", "Rangpur", "রংপুর");
            Add(d, "map.Noakhali", "Noakhali", "নোয়াখালী");

            // Weapons (exact 6 categories)
            Add(d, "wpn.Pistol", "Pistol", "পিস্তল");
            Add(d, "wpn.AssaultRifle", "Assault Rifle", "অ্যাসল্ট রাইফেল");
            Add(d, "wpn.Shotgun", "Shotgun", "শটগান");
            Add(d, "wpn.SniperRifle", "Sniper Rifle", "স্নাইপার রাইফেল");
            Add(d, "wpn.MachineGun", "Machine Gun", "মেশিন গান");
            Add(d, "wpn.Grenade", "Grenade", "গ্রেনেড");
            Add(d, "wpn.upgrade", "Upgrade", "আপগ্রেড");
            Add(d, "wpn.max_tier", "Max Tier", "সর্বোচ্চ স্তর");

            // LAN Lobby & 6-player enforcement
            Add(d, "lan.title", "Local Hotspot / Wi-Fi LAN", "লোকাল হটস্পট / ওয়াই-ফাই LAN");
            Add(d, "lan.host_game", "Host Game", "রুম তৈরি করুন");
            Add(d, "lan.join_game", "Join Game", "রুমে যোগ দিন");
            Add(d, "lan.room_code", "Room Code", "রুম কোড");
            Add(d, "lan.host_ip", "Host IP:Port", "হোস্ট IP:Port");
            Add(d, "lan.manual_join", "Join via Manual IP", "IP দিয়ে যোগ দিন");
            Add(d, "lan.scanning", "Scanning local network...", "লোকাল নেটওয়ার্ক খোঁজা হচ্ছে...");
            Add(d, "lan.hotspot_tip", "Enable phone Hotspot in Android Settings first, then connect up to 5 friends (6 total including host).", "প্রথমে ফোনের Settings থেকে হটস্পট চালু করুন, তারপর সর্বোচ্চ ৫ জন বন্ধু যোগ দিন (হোস্টসহ মোট ৬ জন)।");
            Add(d, "lan.capacity_label", "Players: {0} / 6 (Host Included)", "খেলোয়াড়: {0} / ৬ (হোস্টসহ)");
            Add(d, "lan.host_badge", "HOST", "হোস্ট");
            Add(d, "lan.bot_badge", "AI BOT", "AI বট");
            Add(d, "lan.ready", "Ready", "প্রস্তুত");
            Add(d, "lan.not_ready", "Not Ready", "প্রস্তুত নয়");
            Add(d, "lan.ai_fill", "Optional AI Fill", "ঐচ্ছিক AI বট যোগ");
            Add(d, "lan.team_alpha", "Team Alpha", "টিম আলফা");
            Add(d, "lan.team_bravo", "Team Bravo", "টিম ব্রাভো");
            Add(d, "lan.start_match", "Start Match", "ম্যাচ শুরু করুন");
            Add(d, "lan.leave_room", "Leave Room", "রুম ছাড়ুন");
            Add(d, "lan.err.room_full", "Room is full! Maximum 6 human players including host.", "রুম পূর্ণ! হোস্টসহ সর্বোচ্চ ৬ জন খেলোয়াড় খেলতে পারবে।");
            Add(d, "lan.err.protocol_mismatch", "Protocol version mismatch. Update the game.", "প্রোটোকল ভার্সন মেলেনি। গেমটি আপডেট করুন।");
            Add(d, "lan.err.build_mismatch", "Game version mismatch with host.", "হোস্টের সাথে গেম ভার্সন মেলেনি।");
            Add(d, "lan.err.duplicate_join", "You are already connected to this room.", "আপনি ইতিমধ্যেই এই রুমে যুক্ত আছেন।");
            Add(d, "lan.err.match_started", "Match has already started.", "ম্যাচ ইতিমধ্যেই শুরু হয়ে গেছে।");
            Add(d, "lan.err.host_exited", "Host closed the room.", "হোস্ট রুমটি বন্ধ করেছেন।");
            Add(d, "lan.err.need_min_players", "Need at least 2 human players for LAN.", "LAN ম্যাচের জন্য কমপক্ষে ২ জন খেলোয়াড় প্রয়োজন।");
            Add(d, "lan.err.not_all_ready", "All human players must be Ready.", "সব খেলোয়াড়কে প্রস্তুত হতে হবে।");
            Add(d, "lan.err.invalid_request", "Invalid join request.", "অবৈধ অনুরোধ।");
            Add(d, "lan.err.invalid_ip", "Invalid IP address or port.", "সঠিক IP ঠিকানা অথবা পোর্ট দিন।");

            // HUD & Touch Controls
            Add(d, "hud.kills", "Kills", "কিল");
            Add(d, "hud.deaths", "Deaths", "মৃত্যু");
            Add(d, "hud.score", "Score", "স্কোর");
            Add(d, "hud.wave", "Wave", "ওয়েভ");
            Add(d, "hud.ammo", "Ammo", "গুলি");
            Add(d, "hud.fuel", "Jetpack", "জেটপ্যাক");
            Add(d, "hud.reload", "Reload", "রিলোড");
            Add(d, "hud.jump", "Jump", "লাফ");
            Add(d, "hud.grenade", "Grenade", "গ্রেনেড");
            Add(d, "hud.fire", "Fire", "গুলি");
            Add(d, "hud.pause", "Pause", "বিরতি");
            Add(d, "hud.resume", "Resume", "চালু রাখুন");
            Add(d, "hud.quit", "Quit Match", "ম্যাচ ছাড়ুন");
            Add(d, "hud.double_kill", "DOUBLE KILL!", "ডাবল কিল!");

            // Settings
            Add(d, "settings.title", "Settings", "সেটিংস");
            Add(d, "settings.language", "Language / ভাষা", "ভাষা / Language");
            Add(d, "settings.voice_lang", "Voice Language", "ভয়েসের ভাষা");
            Add(d, "settings.bangla_voice", "Bangla Voice", "বাংলা ভয়েস");
            Add(d, "settings.music", "Music Volume", "মিউজিক ভলিউম");
            Add(d, "settings.sfx", "SFX Volume", "SFX ভলিউম");
            Add(d, "settings.voice", "Voice Volume", "ভয়েস ভলিউম");
            Add(d, "settings.ambience", "Ambience Volume", "পরিবেশের শব্দ");
            Add(d, "settings.mute", "Mute All", "সব শব্দ বন্ধ");
            Add(d, "settings.aim_assist", "Aim Assist", "এইম অ্যাসিস্ট");
            Add(d, "settings.vibration", "Vibration", "ভাইব্রেশন");
            Add(d, "settings.fps_cap", "Target FPS", "টার্গেট FPS");
            Add(d, "settings.btn_opacity", "Touch Button Opacity", "বাটনের স্বচ্ছতা");
            Add(d, "settings.btn_scale", "Touch Button Size", "বাটনের আকার");
            Add(d, "settings.apply", "Apply", "প্রয়োগ করুন");
            Add(d, "settings.back", "Back", "ফিরে যান");

            // Results & Progression
            Add(d, "results.victory", "VICTORY!", "জয়!");
            Add(d, "results.defeat", "DEFEAT", "পরাজয়");
            Add(d, "results.accuracy", "Accuracy", "নির্ভুলতা");
            Add(d, "results.xp_earned", "XP Earned", "অর্জিত XP");
            Add(d, "results.coins_earned", "Coins Earned", "অর্জিত কয়েন");
            Add(d, "results.rematch", "Rematch", "আবার খেলুন");
            Add(d, "results.main_menu", "Main Menu", "মূল মেনু");
            Add(d, "profile.level", "Level", "লেভেল");
            Add(d, "profile.coins", "Coins", "কয়েন");
            Add(d, "profile.nickname", "Nickname", "ডাকনাম");
            Add(d, "save.recovered_notice", "Previous save was damaged; backup restored safely.", "আগের সেভ ফাইল ক্ষতিগ্রস্ত ছিল; ব্যাকআপ থেকে নিরাপদে উদ্ধার করা হয়েছে।");

            // Training
            Add(d, "training.move", "Use left stick or A/D keys to move.", "চলাচলের জন্য বাম স্টিক বা A/D ব্যবহার করুন।");
            Add(d, "training.jump_jet", "Tap Jump or hold Jetpack to reach rooftops.", "ছাদে উঠতে Jump ট্যাপ করুন বা Jetpack ধরে রাখুন।");
            Add(d, "training.aim_fire", "Aim with right stick and tap Fire.", "ডান স্টিক দিয়ে লক্ষ্য ঠিক করে Fire ট্যাপ করুন।");
            Add(d, "training.reload", "Tap Reload when your magazine runs low.", "গুলি কমে গেলে Reload ট্যাপ করুন।");
            Add(d, "training.grenade", "Throw a Grenade at targets behind cover.", "আড়ালের শত্রুর দিকে গ্রেনেড ছুড়ুন।");

            // Bundled Offline Voice Lines (verbatim required Bangla phrases!)
            Add(d, "vo.EnemyAhead", "Enemy ahead!", "শত্রু সামনে!");
            Add(d, "vo.OutOfAmmo", "Out of ammo!", "গুলি শেষ!");
            Add(d, "vo.GrenadeWatchOut", "Watch out for grenade!", "গ্রেনেড থেকে সাবধান!");
            Add(d, "vo.EnemyBehind", "Enemy behind!", "পিছনে শত্রু!");
            Add(d, "vo.WellPlayed", "Well played!", "দারুণ খেলেছ!");
            Add(d, "vo.WeWon", "We won!", "আমরা জিতে গেছি!");
            Add(d, "vo.StartAgain", "Let's fight again!", "আবার লড়াই শুরু করো!");
            Add(d, "vo.DoubleKill", "Double kill!", "ডাবল কিল!");
            Add(d, "vo.MatchStart", "Match started!", "লড়াই শুরু!");
            Add(d, "vo.MatchLost", "Round lost, try again!", "এই রাউন্ড হেরেছ, আবার চেষ্টা করো!");

            // Common UI
            Add(d, "common.confirm", "Confirm", "নিশ্চিত করুন");
            Add(d, "common.cancel", "Cancel", "বাতিল");
            Add(d, "common.close", "Close", "বন্ধ করুন");
            Add(d, "common.loading", "Loading...", "লোড হচ্ছে...");

            return d;
        }
    }
}
