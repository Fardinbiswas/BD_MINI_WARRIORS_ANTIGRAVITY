using UnityEngine;
using BDMiniWarriors.Core;

namespace BDMiniWarriors.Maps
{
    [CreateAssetMenu(menuName = "BD Mini Warriors/Map Definition", fileName = "Map_")]
    public sealed class MapDefinition : ScriptableObject
    {
        public MapId Id;
        public string DisplayNameEnglish;
        public string DisplayNameBangla;
        [TextArea] public string EnvironmentBrief;
        public Sprite Preview;
        public SceneAssetReference Scene;
        [Min(1)] public int RecommendedAiCount = 4;
    }

    /// <summary>String-based scene reference avoids adding an Addressables dependency to the scaffold.</summary>
    [System.Serializable]
    public sealed class SceneAssetReference
    {
        public string SceneName;
    }
}
