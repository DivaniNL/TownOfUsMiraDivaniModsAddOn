namespace DivaniMods.Modifiers.Impostor;

public enum BookieSupportAbility : byte
{
    None,
    JanitorClean,
    Blackmail,
    BootleggerRoleblock,
    Hypnotize,
    UndertakerDrag,
}

public static class BookieSupportAbilities
{
    public static BookieSupportAbility Random()
    {
        return (BookieSupportAbility)UnityEngine.Random.Range(
            (int)BookieSupportAbility.JanitorClean,
            (int)BookieSupportAbility.UndertakerDrag + 1);
    }
}
