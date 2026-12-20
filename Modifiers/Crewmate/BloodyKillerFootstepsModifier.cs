using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using DivaniMods.Options;
using TownOfUs.Assets;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Modules;
using TownOfUs.Utilities;
using TownOfUs.Utilities.Appearances;
using UnityEngine;

namespace DivaniMods.Modifiers.Crewmate;

public sealed class BloodyKillerFootstepsModifier : BaseModifier
{
    public Dictionary<GameObject, SpriteRenderer>? CurrentSteps;
    public bool PrintOnVents;
    public float PrintSize;
    public float PrintDuration;
    public float PrintInterval;
    public bool CheckDistance;
    private Vector3 _lastPos;
    private float _footstepInterval;
    private float _effectEndsAt;

    public override string ModifierName => MiraLocaleManager.Get("DivaniMods.Modifier.BloodyFootsteps", "Bloody Footsteps"); //Appears in Freeplay
    public override bool HideOnUi => true;

    public override void OnActivate()
    {
        CurrentSteps = [];
        var opts = OptionGroupSingleton<BloodyOptions>.Instance;
        PrintSize = opts.FootprintSize;
        PrintInterval = opts.FootprintInterval;
        CheckDistance = (BloodyPrintMode)opts.FootprintMode.Value is BloodyPrintMode.Distance;
        PrintDuration = opts.SingleFootprintFadeSeconds;
        PrintOnVents = opts.ShowFootprintVent;
        _effectEndsAt = Time.time + opts.KillerTrailDurationSeconds;
        _lastPos = Player.transform.position;
        _footstepInterval = 0f;
    }

    public override void OnDeactivate()
    {
        if (CurrentSteps == null)
        {
            return;
        }

        foreach (var step in CurrentSteps)
        {
            Coroutines.Start(FootstepFadeout(step.Key, step.Value));
        }

        CurrentSteps.Clear();
    }

    public override void FixedUpdate()
    {
        if (CurrentSteps == null || Player == null || Player.Data == null || Player.Data.IsDead)
        {
            return;
        }

        if (MeetingHud.Instance || Time.time >= _effectEndsAt)
        {
            ModifierComponent?.RemoveModifier(this);
            return;
        }

        var localPlayer = PlayerControl.LocalPlayer;
        var cantContinue = HasActiveHysteria(localPlayer) || !Player.IsVisibleToOthers();

        var footprintColor = TownOfUsColors.Impostor;

        if (CheckDistance)
        {
            if (cantContinue ||
                Vector3.Distance(_lastPos, Player.transform.position) < PrintInterval)
            {
                return;
            }

            if (!PrintOnVents && IsNearVent())
            {
                return;
            }

            var angle = Mathf.Atan2(Player.MyPhysics.Velocity.y, Player.MyPhysics.Velocity.x) * Mathf.Rad2Deg;

            var footstep = new GameObject("BloodyFootstep")
            {
                transform =
                {
                    parent = ShipStatus.Instance?.transform,
                    position = new Vector3(Player.transform.position.x, Player.transform.position.y, 2.5708f),
                    rotation = Quaternion.AngleAxis(angle - 90, Vector3.forward)
                }
            };

            if (ModCompatibility.IsSubmerged())
            {
                footstep.AddSubmergedComponent("ElevatorMover");
            }

            var sprite = footstep.AddComponent<SpriteRenderer>();
            sprite.sprite = TouAssets.FootprintSprite.LoadAsset();
            sprite.color = footprintColor;
            footstep.layer = LayerMask.NameToLayer("Players");

            footstep.transform.localScale *= new Vector2(1.2f, 1f) * (PrintSize / 10);

            CurrentSteps!.Add(footstep, sprite);
            _lastPos = Player.transform.position;
            Coroutines.Start(FootstepDisappear(footstep, sprite, PrintDuration));
        }
        else
        {
            if (cantContinue || _footstepInterval < PrintInterval)
            {
                _footstepInterval += Time.fixedDeltaTime;
                return;
            }

            if (!PrintOnVents && IsNearVent())
            {
                return;
            }

            var angle = Mathf.Atan2(Player.MyPhysics.Velocity.y, Player.MyPhysics.Velocity.x) * Mathf.Rad2Deg;

            var footstep = new GameObject("BloodyFootstep")
            {
                transform =
                {
                    parent = ShipStatus.Instance?.transform,
                    position = Player.transform.position,
                    rotation = Quaternion.AngleAxis(angle - 90, Vector3.forward)
                }
            };

            if (ModCompatibility.IsSubmerged())
            {
                footstep.AddSubmergedComponent("ElevatorMover");
            }

            var sprite = footstep.AddComponent<SpriteRenderer>();
            sprite.sprite = TouAssets.FootprintSprite.LoadAsset();
            sprite.color = footprintColor;
            footstep.layer = LayerMask.NameToLayer("Players");

            footstep.transform.localScale *= new Vector2(1.2f, 1f) * (PrintSize / 10);

            CurrentSteps!.Add(footstep, sprite);
            Coroutines.Start(FootstepDisappear(footstep, sprite, PrintDuration));

            _footstepInterval = 0;
        }
    }

    public override void OnDeath(DeathReason reason)
    {
        ModifierComponent?.RemoveModifier(this);
    }

    private static bool HasActiveHysteria(PlayerControl? player)
    {
        if (player == null)
        {
            return false;
        }

        foreach (var modifier in player.GetModifiers<HypnotisedModifier>())
        {
            if (modifier.HysteriaActive)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsNearVent()
    {
        var ship = ShipStatus.Instance;
        if (ship == null)
        {
            return false;
        }

        var playerPosition = Player.GetTruePosition();
        foreach (var vent in ship.AllVents)
        {
            if (Vector2.Distance(vent.gameObject.transform.position, playerPosition) < 1f)
            {
                return true;
            }
        }

        return false;
    }

    private static IEnumerator FootstepFadeout(GameObject obj, SpriteRenderer rend)
    {
        if (rend != null)
        {
            yield return MiscUtils.FadeOut(rend, 0.0001f, 0.05f);
        }

        if (obj != null)
        {
            UnityEngine.Object.Destroy(obj);
        }
    }

    private static IEnumerator FootstepDisappear(GameObject obj, SpriteRenderer rend, float duration)
    {
        yield return new WaitForSeconds(duration);
        yield return FootstepFadeout(obj, rend);
    }
}
