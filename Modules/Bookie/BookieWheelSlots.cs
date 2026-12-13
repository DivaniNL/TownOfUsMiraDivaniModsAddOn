using DivaniMods.Assets;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Options.Roles.Impostor.ImpostorSupport;
using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using TownOfUs.Assets;

namespace DivaniMods.Modules.Bookie;

public static class BookieWheelSlots
{
    private static readonly (BookieEffect Effect, bool IsBuff, int Weight)[] Table =
    [
        (BookieEffect.Vision, true, 3),
        (BookieEffect.LowerCooldown, true, 3),
        (BookieEffect.BorrowedSupportAbility, true, 1),
        (BookieEffect.SafetyNet, true, 1),
        (BookieEffect.Ping, true, 1),
        (BookieEffect.Hallucinations, false, 1),
        (BookieEffect.ReducedVision, false, 2),
        (BookieEffect.Drunk, false, 1),
        (BookieEffect.ShuffledNames, false, 1),
        (BookieEffect.MoreCooldown, false, 2),
        (BookieEffect.LightHeadedness, false, 1),
        (BookieEffect.ADHD, false, 1),
        (BookieEffect.Scammed, false, 1),
    ];

    public static bool IsBuff(BookieEffect effect) => Table.Any(x => x.Effect == effect && x.IsBuff);

    public static LoadableAsset<Sprite> GetIcon(BookieEffect effect) => effect switch
    {
        BookieEffect.Vision => TouModifierIcons.Torch,
        BookieEffect.LowerCooldown => TouModifierIcons.Overclocker,
        BookieEffect.MoreCooldown => TouModifierIcons.Diseased,
        BookieEffect.Hallucinations => TouModifierIcons.SixthSense,
        BookieEffect.BorrowedSupportAbility => DivaniAssets.BookieIcon,
        BookieEffect.ReducedVision => DivaniAssets.BlindspotIcon,
        BookieEffect.Drunk => TouModifierIcons.Drunk,
        BookieEffect.ShuffledNames => DivaniAssets.ShuffleIcon,
        BookieEffect.LightHeadedness => TouModifierIcons.Rotting,
        BookieEffect.ADHD => TouModifierIcons.Shy,
        BookieEffect.SafetyNet => TouModifierIcons.FirstRoundShield,
        BookieEffect.Ping => DivaniAssets.UavIcon,
        _ => DivaniAssets.BookieIcon
    };

    public static List<BookieEffect> Build()
    {
        var options = OptionGroupSingleton<BookieOptions>.Instance;
        var slots = new List<BookieEffect>();
        AddSlots(slots, true, (int)options.PositiveEffectSlots);
        AddSlots(slots, false, (int)options.NegativeEffectSlots, options.EnableLightHeadedness);

        for (var i = slots.Count - 1; i > 0; i--)
        {
            var other = UnityEngine.Random.Range(0, i + 1);
            (slots[i], slots[other]) = (slots[other], slots[i]);
        }

        return slots;
    }

    // Drunk and Safety Net do not stack, so they leave the wheel once rolled in a round.
    private static bool IsUsedUp(BookieEffect effect)
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null)
        {
            return false;
        }

        return effect switch
        {
            BookieEffect.Drunk => player.HasModifier<BookieEffectModifier>(mod => mod.Effect == BookieEffect.Drunk),
            BookieEffect.SafetyNet => player.TryGetModifier<BookieUsesModifier>(out var uses) &&
                                      uses.RolledSafetyNetThisRound,
            _ => false
        };
    }

    private static void AddSlots(List<BookieEffect> slots, bool isBuff, int count, bool enableLightHeadedness = true)
    {
        var availableEffects = Table.Where(x => x.IsBuff == isBuff && !IsUsedUp(x.Effect)).ToList();

        if (!enableLightHeadedness)
        {
            availableEffects = availableEffects.Where(x => x.Effect != BookieEffect.LightHeadedness).ToList();
        }

        var slotCount = Math.Clamp(count, 0, availableEffects.Count);

        for (var i = 0; i < slotCount; i++)
        {
            var totalWeight = availableEffects.Sum(x => x.Weight);
            if (totalWeight <= 0)
            {
                break;
            }

            var roll = UnityEngine.Random.Range(0, totalWeight);
            for (var j = 0; j < availableEffects.Count; j++)
            {
                var effect = availableEffects[j];
                if (roll < effect.Weight)
                {
                    slots.Add(effect.Effect);
                    availableEffects.RemoveAt(j);
                    break;
                }

                roll -= effect.Weight;
            }
        }
    }
}
