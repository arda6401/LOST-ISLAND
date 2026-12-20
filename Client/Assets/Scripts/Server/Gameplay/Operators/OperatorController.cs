using System;
using LostIsland.Match;
using LostIsland.Operators;
using LostIsland.Player;
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerEntity))]
public class OperatorController : NetworkBehaviour
{
    [SerializeField] private OperatorDefinition operatordef;

    [SyncVar(hook = nameof(OnAbilityActiveUntilChanged))]
    private double abilityActiveUntil;

    [SyncVar]
    private double abilityReadyAt;

    private PlayerEntity player;
    private PlayerInputSender inputSender;

    private bool matchAllows = true;
    private bool abilityEnabled = true; // only server

    public OperatorDefinition OperatorDefinition => operatordef;
    public float CooldownRemaning
    {
        get
        {
            if (NetworkTime.time < abilityActiveUntil)
                return 0f;

            return Mathf.Max(0f, (float)(abilityReadyAt - NetworkTime.time));
        }
    }
    public float ActiveRemaining =>
    Mathf.Max(0f, (float)(abilityActiveUntil - NetworkTime.time));

    [SyncVar(hook = nameof(OnStateChanged))]
    private AbilityState state = AbilityState.Unavailable;

    public AbilityState CurrentState => state;

    public float RemainingTime { get; private set; }

    public bool IsReady => NetworkTime.time >= abilityReadyAt;

    public event Action<AbilityState> StateChanged;

    #region Lifecycle

    private void Awake()
    {
        player = GetComponent<PlayerEntity>();
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        var mm = MatchManager.Instance;

        if (mm != null)
        {
            mm.ServerStateChanged += OnMatchStateChanged;
            OnMatchStateChanged(mm.State);
        }
        else Recompute();
    }

    public override void OnStopServer()
    {
        if (MatchManager.Instance != null)
            MatchManager.Instance.ServerStateChanged -= OnMatchStateChanged;
    }

    public override void OnStartLocalPlayer()
    {
        inputSender = GetComponent<PlayerInputSender>();

        if (inputSender != null) inputSender.OnAbilityRequested += RequestUseAbility;
    }

    public override void OnStopLocalPlayer()
    {
        if (inputSender != null) inputSender.OnAbilityRequested -= RequestUseAbility;
        inputSender = null;
    }

    #endregion

    #region Server Logic

    [ServerCallback]
    private void FixedUpdate() => Recompute();

    [Server]
    private void OnMatchStateChanged(MatchState state)
    {
        matchAllows = state == MatchState.InProgress;
        Recompute();
    }

    [Server]
    private bool serverTryUseAbility()
    {
        if (player == null || player.IsDead) return false;
        if (operatordef == null || operatordef.Ability == null) return false;
        Recompute();
        if (CurrentState != AbilityState.Ready) return false;

        AbilityDefinition ability = operatordef.Ability;
        if (!ability.ServerExecute(player)) return false;

        double now = NetworkTime.time;
        float usageDuration = ability.UsageDuration;
        float cooldown = ability.Cooldown;

        if (usageDuration > 0)
        {
            abilityActiveUntil = now + usageDuration;
            abilityReadyAt = abilityActiveUntil + cooldown;
        }
        else
        {
            abilityActiveUntil = now;
            abilityReadyAt = now + cooldown;
        }
        Recompute();
        return true;
    }

    [Server]
    public void ServerSetAbilityEnabled(bool value)
    {
        abilityEnabled = value;
        Recompute();
    }

    [Server]
    private void Recompute()
    {
        AbilityDefinition a = operatordef != null ? operatordef.Ability : null;
        double now = NetworkTime.time;

        AbilityState next;
        if (a == null || !abilityEnabled || !matchAllows || player.IsDead) next = AbilityState.Unavailable;
        else if (now < abilityActiveUntil) next = AbilityState.Active;
        else if (now < abilityReadyAt) next = AbilityState.Cooldown;
        else next = AbilityState.Ready;

        state = next;   // değer aynıysa Mirror zaten ağa göndermez
    }

    #endregion

    #region Ability Requests

    [Client]
    public void RequestUseAbility()
    {
        if (!isLocalPlayer) return;
        CmdUseAbility();
    }

    [Command]
    private void CmdUseAbility()
    {
        serverTryUseAbility();
    }

    #endregion

    #region State Callbacks

    private void OnStateChanged(AbilityState oldV, AbilityState newV)
    => StateChanged?.Invoke(newV);

    private void OnAbilityActiveUntilChanged(double oldvalue, double newvalue)
    {
        if (!isLocalPlayer || newvalue <= NetworkTime.time) return;

        float usageDuration = (float)(newvalue - NetworkTime.time);

        RemainingTime = usageDuration;

    }

    #endregion

    #region Effects

    [Server]
    public void ServerSendFx(AbilityFxData fx)
    {
        TargetPlayAbilityFx(connectionToClient, fx);
    }

    [TargetRpc]
    private void TargetPlayAbilityFx(NetworkConnectionToClient target, AbilityFxData fxData)
    {
        AbilityDefinition ability = operatordef != null ? operatordef.Ability : null;
        if (ability != null) ability.ClientPlayFx(fxData);
    }

    #endregion
}
