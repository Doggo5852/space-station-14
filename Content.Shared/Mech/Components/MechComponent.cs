using Content.Shared.FixedPoint;
using Content.Shared.Whitelist;
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using System.Numerics;

namespace Content.Shared.Mech.Components;

/// <summary>
/// A large, pilotable machine that has equipment that is
/// powered via an internal battery.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class MechComponent : Component
{
    

    /// <summary>
    /// How much "health" the mech has left.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite), AutoNetworkedField]
    public FixedPoint2 Integrity;

    /// <summary>
    /// The maximum amount of damage the mech can take.
    /// </summary>
    [DataField, AutoNetworkedField, ViewVariables(VVAccess.ReadWrite)]
    public FixedPoint2 MaxIntegrity = 250;

    /// <summary>
    /// How much energy the mech has.
    /// Derived from the currently inserted battery.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite), AutoNetworkedField]
    public FixedPoint2 Energy = 0;

    /// <summary>
    /// The maximum amount of energy the mech can have.
    /// Derived from the currently inserted battery.
    /// </summary>
    [DataField, AutoNetworkedField, ViewVariables(VVAccess.ReadWrite)]
    public FixedPoint2 MaxEnergy = 0;

    /// <summary>
    /// The slot the battery is stored in.
    /// </summary>
    [ViewVariables]
    public ContainerSlot BatterySlot = default!;

    [ViewVariables]
    public readonly string BatterySlotId = "mech-battery-slot";

    /// <summary>
    /// A multiplier used to calculate how much of the damage done to a mech
    /// is transfered to the pilot
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float MechToPilotDamageMultiplier;

    /// <summary>
    /// Whether the mech has been destroyed and is no longer pilotable.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite), AutoNetworkedField]
    public bool Broken = false;

    /// <summary>
    /// The slot the pilot is stored in.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public ContainerSlot PilotSlot = default!;

    [ViewVariables]
    public readonly string PilotSlotId = "mech-pilot-slot";

    [ViewVariables]
    public readonly string PassengerOneSlotId = "passenger-one-slot";

    [ViewVariables]
    public readonly string PassengerTwoSlotId = "passenger-two-slot";

    /// <summary>
    /// The current selected equipment of the mech.
    /// If null, the mech is using just its fists.
    /// </summary>
    [ViewVariables, AutoNetworkedField]
    public EntityUid? CurrentSelectedEquipment;

    /// <summary>
    /// The maximum amount of equipment items that can be installed in the mech
    /// </summary>
    [DataField("maxEquipmentAmount"), ViewVariables(VVAccess.ReadWrite)]
    public int MaxEquipmentAmount = 3;

    [DataField]
    public int PassengerSeats = 2;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float PrimaryWeaponLimit = 1;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float SecondaryWeaponLimit = 1;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float TertiaryWeaponLimit = 2;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float UtilityWeaponLimit = 1;

    /// <summary>
    /// A whitelist for inserting equipment items.
    /// </summary>
    [DataField]
    public EntityWhitelist? EquipmentWhitelist;

    [DataField]
    public EntityWhitelist? PilotWhitelist;

    /// <summary>
    /// A container for storing the equipment entities.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public Container EquipmentContainer = default!;

    [ViewVariables]
    public readonly string EquipmentContainerId = "mech-equipment-container";

    /// <summary>
    /// How long it takes to enter the mech.
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float EntryDelay = 3;

    /// <summary>
    /// How long it takes to pull *another person*
    /// outside of the mech. You can exit instantly yourself.
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float ExitDelay = 3;

    /// <summary>
    /// How long it takes to pull out the battery.
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float BatteryRemovalDelay = 2;

    [DataField("zoom")]
    public Vector2 Zoom = new(1.8f, 1.8f);


    [DataField("defaultZoom")]
    public Vector2 DefaultZoom = new(1.5f, 1.5f);
    /// <summary>
    /// Whether or not the mech is airtight.
    /// </summary>
    /// <remarks>
    /// This needs to be redone
    /// when mech internals are added
    /// </remarks>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public bool Airtight;

    [DataField]
    public bool MissileLoft = false;

    /// <summary>
    /// The equipment that the mech initially has when it spawns.
    /// Good for things like nukie mechs that start with guns.
    /// </summary>
    [DataField]
    public List<EntProtoId> StartingEquipment = new();

    #region Action Prototypes
    [DataField]
    public EntProtoId MechCycleAction = "ActionMechCycleEquipment";
    [DataField]
    public EntProtoId MechSwapToOneAction = "ActionMechSwapToOneEquipment";
    [DataField]
    public EntProtoId MechSwapToTwoAction = "ActionMechSwapToTwoEquipment";
    [DataField]
    public EntProtoId MechSwapToThreeAction = "ActionMechSwapToThreeEquipment";
    [DataField]
    public EntProtoId MechSwapToFourAction = "ActionMechSwapToFourEquipment";
    [DataField]
    public EntProtoId MechSwapToFiveAction = "ActionMechSwapToFiveEquipment";
    [DataField]
    public EntProtoId MechIRCMToggleAction = "ActionMechToggleIRCM";
    [DataField]
    public EntProtoId MechLoftToggleAction = "ActionMechToggleMissileMode";
    [DataField]
    public EntProtoId MechMoveAmmoToReadyRackAction = "ActionMechMoveAmmoToReadyRack";
    [DataField]
    public EntProtoId MechUiAction = "ActionMechOpenUI";
    [DataField]
    public EntProtoId MechEjectAction = "ActionMechEject";
    #endregion

    #region Visualizer States
    [DataField]
    public string? BaseState;
    [DataField]
    public string? OpenState;
    [DataField]
    public string? BrokenState;
    #endregion

    [DataField] public EntityUid? MechSwapToOneEquipmentEntity;
    [DataField] public EntityUid? MechSwapToTwoEquipmentEntity;
    [DataField] public EntityUid? MechSwapToThreeEquipmentEntity;
    [DataField] public EntityUid? MechSwapToFourEquipmentEntity;
    [DataField] public EntityUid? MechSwapToFiveEquipmentEntity;
    [DataField] public EntityUid? MechIRCMToggleEntity;
    [DataField] public EntityUid? MechLoftToggleEntity;
    [DataField] public EntityUid? MechCycleActionEntity;
    [DataField] public EntityUid? MechUiActionEntity;
    [DataField] public EntityUid? MechMoveAmmoToReadyRackEntity;
    [DataField] public EntityUid? MechEjectActionEntity;
}