using System;
using HarmonyLib;
using MiraAPI.Translation;
using MiraAPI.Modifiers;
using TMPro;
using DivaniMods.Assets;
using DivaniMods.Modules.Monster;
using DivaniMods.Modifiers.Crewmate.CrewmateSupport;
using DivaniMods.Roles.Crewmate.CrewmateSupport;
using TownOfUs;
using TownOfUs.Assets;
using TownOfUs.Patches.Options;
using TownOfUs.Utilities;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace DivaniMods.Patches;

[HarmonyPatch]
public static class RoundChatManager
{
    public enum RoundChat
    {
        Telecom,
        Lover
    }

    public static RoundChat Selected { get; private set; } = RoundChat.Telecom;

    private static GameObject? _switchButton;
    private static TextMeshPro? _statusText;
    private static bool _bgTinted;
    private static bool _chatHiddenForMonster;
    private static float _lastSelfHealTime;

    [HarmonyPostfix]
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
    [HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
    private static void ResetState()
    {
        if (_switchButton != null) Object.Destroy(_switchButton);
        if (_statusText != null) Object.Destroy(_statusText.gameObject);

        _switchButton = null;
        _statusText = null;
        _bgTinted = false;
        _chatHiddenForMonster = false;
        _lastSelfHealTime = 0f;
        Selected = RoundChat.Telecom;
    }

    private static bool LocalPlayerEaten =>
        PlayerControl.LocalPlayer != null &&
        MonsterState.IsEaten(PlayerControl.LocalPlayer.PlayerId);

    private static bool TelecomActive =>
        PlayerControl.LocalPlayer != null && PlayerControl.LocalPlayer.Data != null &&
        !PlayerControl.LocalPlayer.Data.IsDead &&
        !LocalPlayerEaten &&
        PlayerControl.LocalPlayer.HasModifier<TelecomChatModifier>();

    private static bool LoverActive =>
        PlayerControl.LocalPlayer != null && PlayerControl.LocalPlayer.Data != null &&
        !PlayerControl.LocalPlayer.Data.IsDead && !LocalPlayerEaten &&
        PlayerControl.LocalPlayer.IsLover();

    public static bool ShouldSendLover => LoverActive && Selected == RoundChat.Lover;

    public static void HideSwitchButton()
    {
        if (_switchButton != null)
        {
            _switchButton.SetActive(false);
        }
    }

    public static void RestoreChatAfterMonster()
    {
        if (!_chatHiddenForMonster)
        {
            return;
        }

        if (HudManager.InstanceExists && HudManager.Instance.Chat != null)
        {
            var chat = HudManager.Instance.Chat;
            chat.gameObject.SetActive(true);
            chat.SetVisible(true);
        }

        _chatHiddenForMonster = false;
    }

    public static void UpdateChat()
    {
        if (!HudManager.InstanceExists)
        {
            return;
        }

        if (LocalPlayerEaten)
        {
            HideSwitchButton();
            var chatWhileEaten = HudManager.Instance.Chat;
            if (chatWhileEaten != null)
            {
                if (chatWhileEaten.IsOpenOrOpening)
                {
                    chatWhileEaten.Close();
                }

                if (chatWhileEaten.gameObject.activeSelf)
                {
                    chatWhileEaten.SetVisible(false);
                    chatWhileEaten.gameObject.SetActive(false);
                }
            }

            UpdateStatusText(false, false);
            UpdateChatBackground(false, false);
            _chatHiddenForMonster = true;
            return;
        }

        RestoreChatAfterMonster();
        SelfHealTelecomLink();

        var telecom = TelecomActive;
        var lover = LoverActive;

        if (MeetingHud.Instance)
        {
            HideSwitchButton();
            UpdateStatusText(false, false);
            return;
        }

        if (telecom && lover)
        {
            EnsureSwitchButton();
        }
        else
        {
            HideSwitchButton();
            if (!lover)
            {
                Selected = RoundChat.Telecom;
            }
        }

        if (telecom)
        {
            var chat = HudManager.Instance.Chat;
            if (chat != null && !chat.gameObject.activeSelf)
            {
                chat.gameObject.SetActive(true);
                chat.SetVisible(true);
            }

            ApplyMainChatSprite();

            if (chat != null && chat.IsOpenOrOpening && TeamChatPatches.PrivateChatDot != null)
            {
                TeamChatPatches.PrivateChatDot.enabled = false;
            }
        }

        UpdateStatusText(telecom, lover);
        UpdateChatBackground(telecom, lover);
    }

    private static Color ActiveChatColor(bool telecom, bool lover)
    {
        if (lover && (!telecom || Selected == RoundChat.Lover))
        {
            return TownOfUsColors.Lover;
        }

        return DivaniColors.Telecom;
    }

    private static void UpdateChatBackground(bool telecom, bool lover)
    {
        var container = GameObject.Find("ChatScreenContainer");
        var background = container?.transform.FindChild("Background");
        if (background == null)
        {
            return;
        }

        var sr = background.GetComponent<SpriteRenderer>();
        var chat = HudManager.Instance.Chat;
        var active = !MeetingHud.Instance && chat != null && chat.IsOpenOrOpening && (telecom || lover);

        if (active)
        {
            var c = ActiveChatColor(telecom, lover);
            sr.color = new Color(c.r * 0.35f, c.g * 0.35f, c.b * 0.35f, 0.85f);
            _bgTinted = true;
        }
        else if (_bgTinted)
        {
            sr.color = Color.white;
            _bgTinted = false;
        }
    }

    private static void SelfHealTelecomLink()
    {
        if (LobbyBehaviour.Instance != null || ShipStatus.Instance == null || GameData.Instance == null)
        {
            return;
        }

        if (Time.time - _lastSelfHealTime < 2f)
        {
            return;
        }

        var lp = PlayerControl.LocalPlayer;
        if (lp == null || lp.Data == null || lp.Data.IsDead || MeetingHud.Instance)
        {
            return;
        }

        if (lp.Data.Role is not TelecomRole role || role.TargetId == byte.MaxValue || lp.HasModifier<TelecomChatModifier>())
        {
            return;
        }

        var target = GameData.Instance.GetPlayerById(role.TargetId)?.Object;
        if (target != null && target.Data != null && !target.Data.IsDead && !target.Data.Disconnected)
        {
            _lastSelfHealTime = Time.time;
            TelecomRole.RpcSetTransmission(lp, role.TargetId);
        }
    }

    private static void ApplyMainChatSprite()
    {
        var chat = HudManager.InstanceExists ? HudManager.Instance.Chat : null;
        if (chat == null || chat.chatButton == null)
        {
            return;
        }

        var chatButton = chat.chatButton.transform;

        Sprite idle, hover, open;
        if (Selected == RoundChat.Lover)
        {
            idle = TouChatAssets.LoveChatIdle.LoadAsset();
            hover = TouChatAssets.LoveChatHover.LoadAsset();
            open = TouChatAssets.LoveChatOpen.LoadAsset();
        }
        else
        {
            idle = DivaniAssets.TelecomChatIdle.LoadAsset();
            hover = DivaniAssets.TelecomChatHover.LoadAsset();
            open = DivaniAssets.TelecomChatOpen.LoadAsset();
        }

        SetChildSprite(chatButton, "Inactive", idle);
        SetChildSprite(chatButton, "Active", hover);
        SetChildSprite(chatButton, "Selected", open);
    }

    private static void SetChildSprite(Transform parent, string name, Sprite sprite)
    {
        var rend = parent.Find(name)?.GetComponent<SpriteRenderer>();
        if (rend != null) rend.sprite = sprite;
    }

    private static void UpdateStatusText(bool telecom, bool lover)
    {
        var chat = HudManager.InstanceExists ? HudManager.Instance.Chat : null;
        if (chat == null)
        {
            return;
        }

        if (_statusText == null)
        {
            if (chat.sendRateMessageText == null || chat.sendRateMessageText.transform.parent == null)
            {
                return;
            }

            _statusText = Object.Instantiate(chat.sendRateMessageText, chat.sendRateMessageText.transform.parent);
            _statusText.gameObject.SetActive(true);
        }

        if (MeetingHud.Instance || !chat.IsOpenOrOpening || (!telecom && !lover))
        {
            _statusText.text = string.Empty;
            return;
        }

        if (telecom && lover)
        {
            var loverSelected = Selected == RoundChat.Lover;
            _statusText.text = MiraLocaleManager.Get(
                loverSelected
                    ? "DivaniMods.RoundChat.Lover.Switch"
                    : "DivaniMods.RoundChat.Telecom.Switch");
            _statusText.color = loverSelected ? TownOfUsColors.Lover : DivaniColors.Telecom;
        }
        else if (telecom)
        {
            _statusText.text = MiraLocaleManager.Get("DivaniMods.RoundChat.Telecom.Active");

            _statusText.color = DivaniColors.Telecom;
        }
        else
        {
            _statusText.text = MiraLocaleManager.Get("DivaniMods.RoundChat.Lover.Active");
            _statusText.color = TownOfUsColors.Lover;
        }
    }

    private static void EnsureSwitchButton()
    {
        if (_switchButton != null)
        {
            _switchButton.SetActive(true);
            return;
        }

        var container = GameObject.Find("ChatScreenContainer");
        var banMenu = container?.transform.FindChild("BanMenuButton");
        if (banMenu == null)
        {
            return;
        }

        _switchButton = Object.Instantiate(banMenu.gameObject, banMenu.transform.parent);
        var passive = _switchButton.GetComponent<PassiveButton>();
        passive.OnClick = new Button.ButtonClickedEvent();
        passive.OnClick.AddListener(new Action(CycleChat));
        _switchButton.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = TouAssets.TeamChatSwitch.LoadAsset();
        _switchButton.name = "RoundChatSwitch";
        var pos = banMenu.transform.localPosition;
        _switchButton.transform.localPosition = new Vector3(pos.x, pos.y + 1.4f, pos.z);
    }

    private static void CycleChat()
    {
        if (LocalPlayerEaten)
        {
            return;
        }

        Selected = Selected == RoundChat.Telecom ? RoundChat.Lover : RoundChat.Telecom;
        ApplyMainChatSprite();
    }
}
