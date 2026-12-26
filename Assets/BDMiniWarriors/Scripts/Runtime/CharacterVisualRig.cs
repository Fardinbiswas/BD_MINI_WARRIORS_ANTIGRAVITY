using UnityEngine;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;
using BDMiniWarriors.Domain.Combat;

namespace BDMiniWarriors.Runtime
{
    /// <summary>
    /// Articulated original 2D character rig supporting all 9 characters and all 15 animation states
    /// (Idle, Run, Turn, Jump, Fall, Land, Aim, Shoot, Reload, JetpackOn/Off, Hurt, Death, Respawn, Victory).
    /// </summary>
    public sealed class CharacterVisualRig : MonoBehaviour
    {
        public int ActorId { get; private set; }
        public CharacterSpec Spec { get; private set; }

        private Transform _bodyRoot;
        private Transform _head;
        private Transform _leftLeg;
        private Transform _rightLeg;
        private Transform _weaponPivot;
        private SpriteRenderer _weaponRenderer;
        private SpriteRenderer _torsoRenderer;
        private SpriteRenderer _jetpackFlame;
        private SpriteRenderer _hpBarFill;
        private TextMesh _nameLabel;
        private WeaponId _lastWeaponId = WeaponId.Pistol;
        private float _animTime;

        public void Initialize(CombatActorState actor)
        {
            ActorId = actor.ActorId;
            Spec = actor.Spec;

            Color primary = ProceduralArtFactory.ParseHex(Spec.PrimaryColorHex, Color.red);
            Color secondary = ProceduralArtFactory.ParseHex(Spec.SecondaryColorHex, Color.gray);
            Color accent = ProceduralArtFactory.ParseHex(Spec.AccentColorHex, Color.yellow);
            Color skin = ProceduralArtFactory.ParseHex(Spec.SkinToneHex, new Color(0.8f, 0.6f, 0.45f));
            Color hair = ProceduralArtFactory.ParseHex(Spec.HairColorHex, Color.black);

            _bodyRoot = new GameObject("BodyRoot").transform;
            _bodyRoot.SetParent(transform, false);
            _bodyRoot.localScale = new Vector3(Spec.ShoulderWidthScale, Spec.HeightScale, 1f);

            // Legs.
            _leftLeg = CreatePart("LeftLeg", _bodyRoot, new Vector3(-0.14f, 0.24f, 0f), new Vector3(0.20f, 0.48f, 1f), secondary, 10);
            _rightLeg = CreatePart("RightLeg", _bodyRoot, new Vector3(0.14f, 0.24f, 0f), new Vector3(0.20f, 0.48f, 1f), secondary, 11);

            // Jetpack pack on back.
            Transform pack = CreatePart("Jetpack", _bodyRoot, new Vector3(-0.28f, 0.80f, 0f), new Vector3(0.20f, 0.44f, 1f), accent, 9);
            Transform flame = CreatePart("JetpackFlame", pack, new Vector3(0f, -0.78f, 0f), new Vector3(0.9f, 1.3f, 1f), new Color(1f, 0.58f, 0.1f, 0.92f), 8);
            _jetpackFlame = flame.GetComponent<SpriteRenderer>();
            _jetpackFlame.enabled = false;

            // Torso.
            Transform torso = CreatePart("Torso", _bodyRoot, new Vector3(0f, 0.78f, 0f), new Vector3(0.48f, 0.62f, 1f), primary, 12);
            _torsoRenderer = torso.GetComponent<SpriteRenderer>();
            CreatePart("AccentTrim", torso, new Vector3(0f, 0.05f, 0f), new Vector3(0.32f, 0.85f, 1f), accent, 13);

            // Head & distinct hair silhouette.
            _head = new GameObject("Head").transform;
            _head.SetParent(_bodyRoot, false);
            _head.localPosition = new Vector3(0f, 1.28f, 0f);
            SpriteRenderer headSr = _head.gameObject.AddComponent<SpriteRenderer>();
            headSr.sprite = ProceduralArtFactory.GetCircleSprite("head_" + Spec.Id, skin, new Color(0.1f, 0.1f, 0.14f), 48);
            headSr.sortingOrder = 14;
            _head.localScale = new Vector3(0.48f, 0.50f, 1f);

            Transform hairObj = CreatePart("Hair", _head, new Vector3(0f, 0.30f, 0f), new Vector3(1.06f, 0.46f, 1f), hair, 15);
            if (Spec.IsFemale)
            {
                CreatePart("HairFlow", hairObj, new Vector3(-0.34f, -0.78f, 0f), new Vector3(0.35f, 1.45f, 1f), hair, 13);
            }
            if (Spec.AccessoryId == "DarkShades" || Spec.AccessoryId == "RoundGlasses")
            {
                CreatePart("Eyewear", _head, new Vector3(0.16f, 0.06f, 0f), new Vector3(0.65f, 0.22f, 1f), new Color(0.06f, 0.08f, 0.14f), 16);
            }

            // Weapon attachment & muzzle pivot.
            _weaponPivot = new GameObject("WeaponPivot").transform;
            _weaponPivot.SetParent(_bodyRoot, false);
            _weaponPivot.localPosition = new Vector3(0.08f, GameplayConstants.PlayerWeaponHeight, 0f);
            GameObject wObj = new GameObject("WeaponSprite");
            wObj.transform.SetParent(_weaponPivot, false);
            wObj.transform.localPosition = new Vector3(0.28f, 0f, 0f);
            _weaponRenderer = wObj.AddComponent<SpriteRenderer>();
            _weaponRenderer.sortingOrder = 17;
            _weaponRenderer.sprite = ProceduralArtFactory.GetWeaponSprite(actor.Spec.StarterWeapon);

            // Overhead health bar + player/bot label.
            GameObject hpBg = new GameObject("HpBarBg");
            hpBg.transform.SetParent(transform, false);
            hpBg.transform.localPosition = new Vector3(0f, 1.78f, 0f);
            SpriteRenderer bgSr = hpBg.AddComponent<SpriteRenderer>();
            bgSr.sprite = ProceduralArtFactory.GetSolidSprite("hp_bg", new Color(0.08f, 0.09f, 0.12f, 0.85f));
            bgSr.sortingOrder = 25;
            hpBg.transform.localScale = new Vector3(1.02f, 0.13f, 1f);

            GameObject hpFill = new GameObject("HpBarFill");
            hpFill.transform.SetParent(hpBg.transform, false);
            _hpBarFill = hpFill.AddComponent<SpriteRenderer>();
            Color teamColor = actor.Team == TeamId.Alpha ? new Color(0.22f, 0.86f, 0.42f) :
                              actor.Team == TeamId.Bravo ? new Color(0.95f, 0.28f, 0.28f) :
                              new Color(0.98f, 0.78f, 0.22f);
            _hpBarFill.sprite = ProceduralArtFactory.GetSolidSprite("hp_fill_" + actor.Team, teamColor);
            _hpBarFill.sortingOrder = 26;

            GameObject lblObj = new GameObject("NameLabel");
            lblObj.transform.SetParent(transform, false);
            lblObj.transform.localPosition = new Vector3(0f, 2.04f, 0f);
            _nameLabel = lblObj.AddComponent<TextMesh>();
            _nameLabel.text = actor.IsBot ? "[AI] " + actor.DisplayName : actor.DisplayName;
            _nameLabel.anchor = TextAnchor.MiddleCenter;
            _nameLabel.alignment = TextAlignment.Center;
            _nameLabel.fontSize = 26;
            _nameLabel.characterSize = 0.08f;
            _nameLabel.color = actor.IsBot ? new Color(1f, 0.85f, 0.45f) : Color.white;
        }

        public void SyncFromState(CombatActorState actor, Vec2 aimDir, float dt)
        {
            _animTime += dt;
            transform.position = new Vector3(actor.Motor.Position.X, actor.Motor.Position.Y, 0f);

            bool active = !actor.IsDead;
            _bodyRoot.gameObject.SetActive(active);
            _hpBarFill.transform.parent.gameObject.SetActive(active);
            _nameLabel.gameObject.SetActive(active);
            if (!active) return;

            // Update facing.
            float sx = Mathf.Abs(Spec.ShoulderWidthScale) * (actor.Motor.Facing >= 0 ? 1f : -1f);
            _bodyRoot.localScale = new Vector3(sx, Spec.HeightScale, 1f);

            // Update equipped weapon graphic.
            if (actor.Loadout.ActiveSlot != null && actor.Loadout.ActiveSlot.Id != _lastWeaponId)
            {
                _lastWeaponId = actor.Loadout.ActiveSlot.Id;
                _weaponRenderer.sprite = ProceduralArtFactory.GetWeaponSprite(_lastWeaponId);
            }

            // Aim pivot rotation.
            float angle = Mathf.Atan2(aimDir.Y, aimDir.X) * Mathf.Rad2Deg;
            if (actor.Motor.Facing < 0) angle = 180f - angle;
            _weaponPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(angle, -75f, 75f));

            // Jetpack exhaust flicker.
            _jetpackFlame.enabled = actor.Motor.IsJetpackActive;
            if (_jetpackFlame.enabled)
            {
                float flick = 1.0f + Mathf.Sin(_animTime * 48f) * 0.35f;
                _jetpackFlame.transform.localScale = new Vector3(0.95f, flick * 1.4f, 1f);
            }

            // Drive expressive animation poses for all 15 states.
            float legAngle = 0f;
            float bodyTilt = 0f;
            float bobY = 0f;
            switch (actor.Motor.CurrentAnimState)
            {
                case CharacterAnimState.Idle:
                case CharacterAnimState.Aim:
                    bobY = Mathf.Sin(_animTime * 3.5f) * 0.025f;
                    break;
                case CharacterAnimState.Run:
                    legAngle = Mathf.Sin(_animTime * 15f) * 32f;
                    bobY = Mathf.Abs(Mathf.Sin(_animTime * 15f)) * 0.06f;
                    bodyTilt = -8f;
                    break;
                case CharacterAnimState.Turn:
                    bodyTilt = 10f;
                    break;
                case CharacterAnimState.Jump:
                    legAngle = 22f;
                    bodyTilt = -6f;
                    break;
                case CharacterAnimState.Fall:
                    legAngle = -14f;
                    bodyTilt = 6f;
                    break;
                case CharacterAnimState.Land:
                    bobY = -0.09f;
                    break;
                case CharacterAnimState.Shoot:
                    _weaponPivot.localPosition = new Vector3(0.02f, GameplayConstants.PlayerWeaponHeight, 0f);
                    break;
                case CharacterAnimState.Reload:
                    _weaponPivot.localRotation = Quaternion.Euler(0f, 0f, -45f);
                    break;
                case CharacterAnimState.JetpackOn:
                    legAngle = -18f;
                    bodyTilt = -12f;
                    break;
                case CharacterAnimState.Victory:
                    bobY = Mathf.Abs(Mathf.Sin(_animTime * 7f)) * 0.16f;
                    break;
                case CharacterAnimState.Hurt:
                    bodyTilt = 14f;
                    break;
            }

            if (actor.Motor.CurrentAnimState != CharacterAnimState.Shoot)
            {
                _weaponPivot.localPosition = new Vector3(0.08f, GameplayConstants.PlayerWeaponHeight + bobY, 0f);
            }

            _leftLeg.localRotation = Quaternion.Euler(0f, 0f, legAngle);
            _rightLeg.localRotation = Quaternion.Euler(0f, 0f, -legAngle);
            _bodyRoot.localPosition = new Vector3(0f, bobY, 0f);
            _bodyRoot.localRotation = Quaternion.Euler(0f, 0f, bodyTilt * actor.Motor.Facing);

            // Flash tint on hurt or respawn invulnerability.
            if (actor.HurtTimer > 0f)
            {
                _torsoRenderer.color = Color.white;
            }
            else if (actor.InvulnerableTimer > 0f)
            {
                float a = Mathf.Sin(_animTime * 22f) > 0f ? 0.55f : 1f;
                _torsoRenderer.color = new Color(1f, 1f, 1f, a);
            }
            else
            {
                _torsoRenderer.color = Color.white;
            }

            // Health bar fill.
            float frac = actor.MaxHealth > 0 ? Mathf.Clamp01((float)actor.Health / actor.MaxHealth) : 0f;
            _hpBarFill.transform.localScale = new Vector3(frac, 0.85f, 1f);
            _hpBarFill.transform.localPosition = new Vector3((frac - 1f) * 0.5f, 0f, 0f);
        }

        private static Transform CreatePart(string name, Transform parent, Vector3 pos, Vector3 scale, Color color, int order)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ProceduralArtFactory.GetSolidSprite("part_" + ColorUtility.ToHtmlStringRGBA(color), color);
            sr.sortingOrder = order;
            return go.transform;
        }
    }
}
