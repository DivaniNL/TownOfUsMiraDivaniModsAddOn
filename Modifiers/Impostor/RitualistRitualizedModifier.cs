using AmongUs.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;
using TownOfUs.Modifiers;
using TownOfUs.Utilities;

namespace DivaniMods.Modifiers.Impostor;

public sealed class RitualistRitualizedModifier(ushort roleId) : BaseRevealModifier
{
    public override ChangeRoleResult ChangeRoleResult { get; set; } = ChangeRoleResult.Nothing;
    public override RoleBehaviour? ShownRole { get; set; } = RoleManager.Instance.GetRole((RoleTypes)roleId);

    public override bool RevealRole { get; set; } = true;
    public override bool Visible { get; set; } = true;

    public override void FixedUpdate()
    {
        Visible = PlayerControl.LocalPlayer.IsImpostorAligned();
    }
}