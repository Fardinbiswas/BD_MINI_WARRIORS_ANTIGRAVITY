using UnityEngine;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Characters
{
    [CreateAssetMenu(menuName = "BD Mini Warriors/Character Definition", fileName = "Character_")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        public CharacterId Id;
        public string DisplayNameEnglish;
        public string DisplayNameBangla;
        [TextArea] public string GameplayDescription;
        public Sprite Portrait;
        public GameObject CharacterPrefab;
        [Min(1)] public int MaxHealth = 100;
        [Min(0.1f)] public float MoveSpeed = 6f;
        [Min(0f)] public float JumpForce = 10f;
        [Min(0f)] public float JetpackFuelSeconds = 3f;
    }
}
