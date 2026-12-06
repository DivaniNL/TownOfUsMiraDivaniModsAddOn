using System;
using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MiraAPI.Hud;
using MiraAPI.Networking;
using Reactor.Utilities.Attributes;
using DivaniMods.Assets;
using DivaniMods.Buttons.Impostor.ImpostorKilling;
using DivaniMods.Networking.Impostor.ImpostorKilling;
using TownOfUs;
using TownOfUs.Networking;
using TownOfUs.Utilities;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DivaniMods.Modules.Mosquito;

[RegisterInIl2Cpp]
public sealed class MosquitoObject : MonoBehaviour
{
    public MosquitoObject(IntPtr cppPtr) : base(cppPtr)
    {
    }

    private const float ContactRadius = 0.45f;
    private const float MaxLifetime = 20f;
    private const float BeanBaseSpeed = 2.5f;
    private const float SpeedMultiplier = 1f;
    private const float BodyCenterOffset = 0.3636f;

    public static byte PendingStingTargetId { get; set; } = byte.MaxValue;

    public byte ShooterId { get; set; } = byte.MaxValue;
    public byte TargetId { get; set; } = byte.MaxValue;
    public Vector2 Destination { get; set; }
    public bool Aimbot { get; set; }

    private SpriteRenderer? _rend;
    private float _speed;
    private float _life;
    private bool _stung;
    private bool _swatted;
    private bool _swatSoundPlayed;
    private Camera? _pipCamera;

    [HideFromIl2Cpp]
    public void Configure(byte shooterId, byte targetId, Vector2 destination, bool aimbot)
    {
        ShooterId = shooterId;
        TargetId = targetId;
        Destination = destination;
        Aimbot = aimbot;
    }

    private void Start()
    {
        _rend = gameObject.GetComponent<SpriteRenderer>();
        if (_rend == null)
        {
            _rend = gameObject.AddComponent<SpriteRenderer>();
        }

        _rend.sprite = DivaniAssets.MosquitoObjectSprite.LoadAsset();
        transform.localScale = new Vector3(0.5f, 0.5f, 1f);

        var local = PlayerControl.LocalPlayer;
        if (local != null && (local.PlayerId == TargetId || local.PlayerId == ShooterId))
        {
            var hud = HudManager.Instance;
            if (hud != null && hud.ShadowQuad != null)
            {
                _rend.sortingLayerID = hud.ShadowQuad.sortingLayerID;
                _rend.sortingOrder = hud.ShadowQuad.sortingOrder + 50;
            }
            else
            {
                _rend.sortingOrder = 1000;
            }
        }

        SetupClickable();

        var speedMod = 1f;
        if (GameOptionsManager.Instance != null)
        {
            speedMod = GameOptionsManager.Instance.CurrentGameOptions.GetFloat(FloatOptionNames.PlayerSpeedMod);
        }

        _speed = speedMod * BeanBaseSpeed * SpeedMultiplier;
        EnsurePiPCamera();
    }

    private void LateUpdate()
    {
        if (_pipCamera == null)
        {
            EnsurePiPCamera();
        }

        if (_pipCamera == null)
        {
            return;
        }

        var position = transform.position;
        var cameraPosition = _pipCamera.transform.position;
        _pipCamera.transform.position = new Vector3(position.x, position.y, cameraPosition.z);
        ApplyPiPLayout();
    }

    private void OnDestroy()
    {
        if (_pipCamera != null)
        {
            UnityEngine.Object.Destroy(_pipCamera.gameObject);
            _pipCamera = null;
        }
    }

    private void EnsurePiPCamera()
    {
        var local = PlayerControl.LocalPlayer;
        var mainCamera = Camera.main;
        if (local == null || local.PlayerId != ShooterId || mainCamera == null)
        {
            return;
        }

        _pipCamera = UnityEngine.Object.Instantiate(mainCamera);
        _pipCamera.gameObject.name = "Divani-MosquitoCam";
        _pipCamera.gameObject.tag = "Untagged";
        _pipCamera.orthographicSize = 1.5f;

        for (var i = _pipCamera.transform.childCount - 1; i >= 0; i--)
        {
            UnityEngine.Object.Destroy(_pipCamera.transform.GetChild(i).gameObject);
        }

        var followerCamera = _pipCamera.GetComponent<FollowerCamera>();
        if (followerCamera != null)
        {
            UnityEngine.Object.Destroy(followerCamera);
        }

        _pipCamera.nearClipPlane = -1f;
        _pipCamera.depth = mainCamera.depth + 1f;
        _pipCamera.gameObject.SetActive(true);
    }

    private void ApplyPiPLayout()
    {
        if (_pipCamera == null || Screen.width <= 0 || Screen.height <= 0)
        {
            return;
        }

        var location = ParasitePiPUtilities.GetEffectiveLocation();
        var aspect = (float)Screen.height / Screen.width;
        var width = Mathf.Clamp(0.3f * ParasitePiPUtilities.GetScaleMultiplier(), 0f, 1f);
        var height = Mathf.Clamp(aspect * width, 0f, 1f);
        var marginX = 0.04f;
        var marginY = aspect * 0.04f;
        var x = location switch
        {
            ParasitePiPLocation.TopRight or ParasitePiPLocation.MiddleRight or
                ParasitePiPLocation.BottomRight => 1f - width - marginX,
            _ => marginX
        };
        var y = location switch
        {
            ParasitePiPLocation.TopLeft or ParasitePiPLocation.TopRight => 1f - height - marginY,
            ParasitePiPLocation.MiddleLeft or ParasitePiPLocation.MiddleRight => (1f - height) * 0.5f,
            _ => marginY
        };

        _pipCamera.rect = new Rect(
            Mathf.Clamp(x, 0f, 1f - width),
            Mathf.Clamp(y, 0f, 1f - height),
            width,
            height);
    }

    private void Update()
    {
        if (!ShipStatus.Instance || MeetingHud.Instance)
        {
            Destroy(gameObject);
            return;
        }

        var target = GetPlayer(TargetId);
        if (target == null || target.Data == null || target.Data.Disconnected || target.Data.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        var owner = PlayerControl.LocalPlayer;
        if (owner != null && owner.PlayerId == ShooterId)
        {
            owner.SetKillTimer(owner.GetKillCooldown());

            var sting = CustomButtonSingleton<MosquitoStingButton>.Instance;
            if (sting != null && sting.Timer < sting.Cooldown)
            {
                sting.Timer = sting.Cooldown;
            }
        }

        var targetPos = target.GetTruePosition() + (Vector2.up * BodyCenterOffset);
        var dest = Aimbot ? targetPos : Destination;
        var pos = (Vector2)transform.position;
        var delta = dest - pos;
        var step = _speed * Time.deltaTime;
        var next = delta.magnitude <= step ? dest : pos + (delta.normalized * step);

        transform.position = new Vector3(next.x, next.y, (next.y / 1000f) - 0.5f);

        if (_rend != null && Mathf.Abs(delta.x) > 0.001f)
        {
            _rend.flipX = delta.x < 0f;
        }

        if (!_stung && Vector2.Distance(next, targetPos) <= ContactRadius)
        {
            _stung = true;

            var local = PlayerControl.LocalPlayer;
            if (local != null && local.PlayerId == ShooterId)
            {
                var shooter = GetPlayer(ShooterId);
                if (shooter != null && !shooter.HasDied() && !target.HasDied())
                {
                    PendingStingTargetId = target.PlayerId;
                    shooter.RpcSpecialMurder(
                        target,
                        MeetingCheck.OutsideMeeting,
                        isIndirect: true,
                        teleportMurderer: false,
                        showKillAnim: false,
                        playKillSound: true,
                        causeOfDeath: "Mosquito");
                    MosquitoRpc.ResetStingCooldown(ShooterId);
                }
            }

            Destroy(gameObject);
            return;
        }

        if (!Aimbot && delta.magnitude <= 0.05f)
        {
            Destroy(gameObject);
            return;
        }

        _life += Time.deltaTime;
        if (_life > MaxLifetime)
        {
            Destroy(gameObject);
        }
    }

    [HideFromIl2Cpp]
    private void SetupClickable()
    {
        gameObject.layer = LayerMask.NameToLayer("Players");

        var collider = gameObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(3f, 3f);

        var passive = gameObject.AddComponent<PassiveButton>();
        passive.OnClick = new Button.ButtonClickedEvent();
        passive.OnClick.AddListener((Action)(() => OnSwatClicked()));
        passive.OnMouseOver = new UnityEvent();
        passive.OnMouseOut = new UnityEvent();
        passive.Colliders = (Il2CppReferenceArray<Collider2D>)new Collider2D[] { collider };
    }

    [HideFromIl2Cpp]
    private void OnSwatClicked()
    {
        if (_stung || _swatted)
        {
            return;
        }

        var local = PlayerControl.LocalPlayer;
        if (local == null || local.Data == null || local.Data.IsDead)
        {
            return;
        }

        _swatted = true;
        MosquitoRpc.RpcSwatMosquito(local, ShooterId);
    }

    [HideFromIl2Cpp]
    public void Swat()
    {
        if (_swatSoundPlayed)
        {
            return;
        }

        _swatSoundPlayed = true;
        PlaySwatSound();
        Destroy(gameObject);
    }

    [HideFromIl2Cpp]
    private void PlaySwatSound()
    {
        if (SoundManager.Instance == null)
        {
            return;
        }

        var clip = DivaniAssets.MosquitoSwatSound.LoadAsset();
        if (clip == null)
        {
            return;
        }

        var local = PlayerControl.LocalPlayer;
        if (local == null || local.Data == null)
        {
            return;
        }

        var distance = Vector2.Distance(local.GetTruePosition(), (Vector2)transform.position);
        var volume = Mathf.Clamp01(1f - (distance / 5f));
        if (volume <= 0f)
        {
            return;
        }

        SoundManager.Instance.PlaySound(clip, false, volume);
    }

    [HideFromIl2Cpp]
    public static void DestroyAll()
    {
        PendingStingTargetId = byte.MaxValue;

        foreach (var mosquito in UnityEngine.Object.FindObjectsOfType<MosquitoObject>())
        {
            if (mosquito != null)
            {
                UnityEngine.Object.Destroy(mosquito.gameObject);
            }
        }
    }

    [HideFromIl2Cpp]
    private static PlayerControl? GetPlayer(byte id)
    {
        return GameData.Instance == null ? null : GameData.Instance.GetPlayerById(id)?.Object;
    }
}
