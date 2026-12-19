using UnityEngine;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Weapons
{
    [CreateAssetMenu(menuName = "BD Mini Warriors/Weapon Definition", fileName = "Weapon_")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        public WeaponId Id;
        public string DisplayNameEnglish;
        public string DisplayNameBangla;
        public Sprite Icon;
        public GameObject WeaponPrefab;
        [Min(0)] public int Damage = 10;
        [Min(0.01f)] public float FireInterval = 0.2f;
        [Min(0f)] public float ReloadSeconds = 1.5f;
        [Min(1)] public int MagazineSize = 30;
        [Min(0f)] public float ProjectileSpeed = 18f;
    }
}
