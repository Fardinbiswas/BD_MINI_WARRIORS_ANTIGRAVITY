using UnityEngine;
using UnityEngine.EventSystems;
using BDMiniWarriors.Core;
using BDMiniWarriors.Domain.Characters;
#if BDMW_INPUT_SYSTEM_AVAILABLE
using UnityEngine.InputSystem;
#endif

namespace BDMiniWarriors.Runtime
{
    /// <summary>Live touch input state written by on-screen mobile HUD controls.</summary>
    public sealed class VirtualTouchState
    {
        public Vector2 MoveStick;
        public Vector2 AimStick;
        public bool AimActive;
        public bool JumpHeld;
        public bool JumpQueued;
        public bool JetpackHeld;
        public bool FireHeld;
        public bool FireQueued;
        public bool ReloadQueued;
        public bool GrenadeQueued;
        public int WeaponSwitchDelta;
        public bool DropThroughHeld;

        public void ResetAll()
        {
            MoveStick = Vector2.zero;
            AimStick = Vector2.zero;
            AimActive = false;
            JumpHeld = false;
            JumpQueued = false;
            JetpackHeld = false;
            FireHeld = false;
            FireQueued = false;
            ReloadQueued = false;
            GrenadeQueued = false;
            WeaponSwitchDelta = 0;
            DropThroughHeld = false;
        }
    }

    /// <summary>Combines mobile touch HUD inputs with keyboard/mouse fallback for Editor testing.</summary>
    public sealed class LocalInputCollector
    {
        private uint _sequence = 1;
        private Vector2 _lastAim = Vector2.right;

        public PlayerInputFrame Capture(VirtualTouchState touch, Camera gameplayCamera, Vector2 playerWorldCenter, bool aimAssistEnabled)
        {
            PlayerInputFrame frame = new PlayerInputFrame();
            frame.Sequence = _sequence++;
            frame.RequestedWeaponSlot = -1;

            float moveX = touch != null ? touch.MoveStick.x : 0f;
            bool drop = touch != null && (touch.DropThroughHeld || touch.MoveStick.y < -0.65f);
            bool jumpHeld = touch != null && touch.JumpHeld;
            bool jumpPressed = touch != null && touch.JumpQueued;
            bool jetHeld = touch != null && touch.JetpackHeld;
            bool fireHeld = touch != null && touch.FireHeld;
            bool firePressed = touch != null && touch.FireQueued;
            bool reloadPressed = touch != null && touch.ReloadQueued;
            bool grenadePressed = touch != null && touch.GrenadeQueued;
            int switchDelta = touch != null ? touch.WeaponSwitchDelta : 0;

            Vector2 aimDir = _lastAim;
            if (touch != null && touch.AimActive && touch.AimStick.sqrMagnitude > 0.04f)
            {
                aimDir = touch.AimStick.normalized;
                _lastAim = aimDir;
            }
            else if (Mathf.Abs(moveX) > 0.25f)
            {
                aimDir = new Vector2(moveX >= 0f ? 1f : -1f, 0f);
                _lastAim = aimDir;
            }

            // Clear one-shot queued edges on touch state.
            if (touch != null)
            {
                touch.JumpQueued = false;
                touch.FireQueued = false;
                touch.ReloadQueued = false;
                touch.GrenadeQueued = false;
                touch.WeaponSwitchDelta = 0;
            }

#if BDMW_INPUT_SYSTEM_AVAILABLE
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveX = -1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveX = 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) drop = true;
                if (kb.spaceKey.isPressed || kb.wKey.isPressed || kb.upArrowKey.isPressed) jumpHeld = true;
                if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame) jumpPressed = true;
                if (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed || kb.eKey.isPressed) jetHeld = true;
                if (kb.rKey.wasPressedThisFrame) reloadPressed = true;
                if (kb.gKey.wasPressedThisFrame) grenadePressed = true;
                if (kb.qKey.wasPressedThisFrame) switchDelta = 1;
                if (kb.digit1Key.wasPressedThisFrame) frame.RequestedWeaponSlot = 0;
                if (kb.digit2Key.wasPressedThisFrame) frame.RequestedWeaponSlot = 1;
                if (kb.digit3Key.wasPressedThisFrame) frame.RequestedWeaponSlot = 2;
            }
            Mouse mouse = Mouse.current;
            bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (mouse != null && !overUi)
            {
                if (mouse.leftButton.isPressed) fireHeld = true;
                if (mouse.leftButton.wasPressedThisFrame) firePressed = true;
                if (mouse.rightButton.wasPressedThisFrame) grenadePressed = true;
                if (gameplayCamera != null)
                {
                    Vector2 mp = mouse.position.ReadValue();
                    Vector3 world = gameplayCamera.ScreenToWorldPoint(new Vector3(mp.x, mp.y, -gameplayCamera.transform.position.z));
                    Vector2 d = new Vector2(world.x - playerWorldCenter.x, world.y - playerWorldCenter.y);
                    if (d.sqrMagnitude > 0.04f)
                    {
                        aimDir = d.normalized;
                        _lastAim = aimDir;
                    }
                }
            }
#else
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveX = -1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveX = 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) drop = true;
            if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) jumpHeld = true;
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) jumpPressed = true;
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.E)) jetHeld = true;
            if (Input.GetKeyDown(KeyCode.R)) reloadPressed = true;
            if (Input.GetKeyDown(KeyCode.G)) grenadePressed = true;
            if (Input.GetKeyDown(KeyCode.Q)) switchDelta = 1;
            if (Input.GetKeyDown(KeyCode.Alpha1)) frame.RequestedWeaponSlot = 0;
            if (Input.GetKeyDown(KeyCode.Alpha2)) frame.RequestedWeaponSlot = 1;
            if (Input.GetKeyDown(KeyCode.Alpha3)) frame.RequestedWeaponSlot = 2;

            bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (!overUi && !Input.touchSupported)
            {
                if (Input.GetMouseButton(0)) fireHeld = true;
                if (Input.GetMouseButtonDown(0)) firePressed = true;
                if (Input.GetMouseButtonDown(1)) grenadePressed = true;
                if (gameplayCamera != null)
                {
                    Vector3 world = gameplayCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -gameplayCamera.transform.position.z));
                    Vector2 d = new Vector2(world.x - playerWorldCenter.x, world.y - playerWorldCenter.y);
                    if (d.sqrMagnitude > 0.04f)
                    {
                        aimDir = d.normalized;
                        _lastAim = aimDir;
                    }
                }
            }
#endif

            frame.MoveX = Mathf.Clamp(moveX, -1f, 1f);
            frame.DropThrough = drop;
            frame.JumpHeld = jumpHeld;
            frame.JumpPressed = jumpPressed;
            frame.JetpackHeld = jetHeld;
            frame.FireHeld = fireHeld;
            frame.FirePressed = firePressed;
            frame.ReloadPressed = reloadPressed;
            frame.ThrowGrenadePressed = grenadePressed;
            frame.WeaponSwitchDelta = switchDelta;
            frame.AimDirection = new Vec2(aimDir.x, aimDir.y);
            return frame;
        }
    }

    /// <summary>Touch drag handler for virtual movement or aim joysticks.</summary>
    public sealed class VirtualJoystickPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform HandleRect;
        public float MaxRadius = 56f;
        public bool IsAimStick = false;
        public VirtualTouchState TargetState;

        private RectTransform _baseRect;

        private void Awake()
        {
            _baseRect = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            UpdateStick(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateStick(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (HandleRect != null) HandleRect.anchoredPosition = Vector2.zero;
            if (TargetState != null)
            {
                if (IsAimStick)
                {
                    TargetState.AimStick = Vector2.zero;
                    TargetState.AimActive = false;
                    TargetState.FireHeld = false;
                }
                else
                {
                    TargetState.MoveStick = Vector2.zero;
                }
            }
        }

        private void UpdateStick(PointerEventData eventData)
        {
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_baseRect, eventData.position, eventData.pressEventCamera, out local))
            {
                return;
            }
            Vector2 clamped = Vector2.ClampMagnitude(local, MaxRadius);
            if (HandleRect != null) HandleRect.anchoredPosition = clamped;

            Vector2 norm = MaxRadius > 1f ? clamped / MaxRadius : Vector2.zero;
            if (TargetState != null)
            {
                if (IsAimStick)
                {
                    TargetState.AimStick = norm;
                    TargetState.AimActive = norm.sqrMagnitude > 0.08f;
                    if (norm.sqrMagnitude > 0.45f) TargetState.FireHeld = true;
                }
                else
                {
                    TargetState.MoveStick = norm;
                }
            }
        }
    }

    /// <summary>Touch press/hold/release button feeding VirtualTouchState flags.</summary>
    public sealed class VirtualActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public enum ButtonRole { Jump, Jetpack, Fire, Reload, Grenade, SwitchWeapon }
        public ButtonRole Role;
        public VirtualTouchState TargetState;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (TargetState == null) return;
            switch (Role)
            {
                case ButtonRole.Jump:
                    TargetState.JumpHeld = true;
                    TargetState.JumpQueued = true;
                    break;
                case ButtonRole.Jetpack:
                    TargetState.JetpackHeld = true;
                    break;
                case ButtonRole.Fire:
                    TargetState.FireHeld = true;
                    TargetState.FireQueued = true;
                    break;
                case ButtonRole.Reload:
                    TargetState.ReloadQueued = true;
                    break;
                case ButtonRole.Grenade:
                    TargetState.GrenadeQueued = true;
                    break;
                case ButtonRole.SwitchWeapon:
                    TargetState.WeaponSwitchDelta = 1;
                    break;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (TargetState == null) return;
            switch (Role)
            {
                case ButtonRole.Jump:
                    TargetState.JumpHeld = false;
                    break;
                case ButtonRole.Jetpack:
                    TargetState.JetpackHeld = false;
                    break;
                case ButtonRole.Fire:
                    TargetState.FireHeld = false;
                    break;
            }
        }
    }
}
