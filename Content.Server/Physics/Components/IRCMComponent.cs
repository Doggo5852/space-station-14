namespace Content.Server.Physics.Components;

[RegisterComponent]
public sealed partial class IRCMComponent : Component
{
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public bool Enabled = false;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float IrcmRange = 10f;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float IrcmPower = 1f; //if IRCM power > IRCCM power, missile gets jammed
}