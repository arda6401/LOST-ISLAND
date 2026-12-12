using System;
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

    public enum AbilityState
    {
        Ready,
        Active,
        Cooldown
    }


    private PlayerEntity player;
    private PlayerInputSender inputSender;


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


    public AbilityState CurrentState { get; private set; }
    public float RemainingTime { get; private set; }


    public bool IsReady => NetworkTime.time >= abilityReadyAt;



    public event Action<float> AbilityStarted;
    public event Action AbilityEnded;
    public event Action<float> CooldownStarted;
    public event Action AbilityReady;

    private void Awake()
    {
        player = GetComponent<PlayerEntity>();
    }


    [ServerCallback]
    private void FixedUpdate()
    {
        if (player == null || player.IsDead) return;

        double now = NetworkTime.time;
        AbilityState nextState;

        if (now < abilityActiveUntil)
        {
            nextState = AbilityState.Active;
            RemainingTime = (float)(abilityActiveUntil - now);

        }
        else if (now < abilityReadyAt)
        {
            nextState = AbilityState.Cooldown;
            RemainingTime = (float)(abilityReadyAt - now);
        }
        else
        {
            nextState = AbilityState.Ready;
            RemainingTime = 0f;
        }
        if (nextState == CurrentState) return;


        CurrentState = nextState;
        switch (CurrentState)
        {
            case AbilityState.Cooldown:
                CooldownStarted?.Invoke(RemainingTime);
                break;
            case AbilityState.Ready:
                abilityActiveUntil = 0;
                abilityReadyAt = 0;
                AbilityReady?.Invoke();
                break;
        }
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


    [Server]
    private bool serverTryUseAbility()
    {
        if (player == null || player.IsDead) return false;
        if (operatordef == null || operatordef.Ability == null) return false;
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
        return true;
    }



    private void OnAbilityActiveUntilChanged(double oldvalue, double newvalue)
    {
        if (!isLocalPlayer || newvalue <= NetworkTime.time) return;

        float usageDuration = (float)(newvalue - NetworkTime.time);
        CurrentState = AbilityState.Active;
        RemainingTime = usageDuration;
        AbilityStarted?.Invoke(usageDuration);
    }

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




}
