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


    [SyncVar] private double abilityReadyAt;


    private PlayerEntity player;
    private PlayerInputSender inputSender;


    public OperatorDefinition OperatorDefinition => operatordef;
    public float CooldownRemaning =>
    Mathf.Max(0f, (float)(abilityReadyAt - NetworkTime.time));

    public bool IsReady => CooldownRemaning <= 0f;


    private void Awake()
    {
        player = GetComponent<PlayerEntity>();
    }
    public override void OnStartLocalPlayer()
    {
        inputSender = GetComponent<PlayerInputSender>();

        if(inputSender != null) inputSender.OnAbilityRequested += RequestUseAbility;
    }
    public override void OnStopLocalPlayer()
    {
        if(inputSender != null) inputSender.OnAbilityRequested -= RequestUseAbility;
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
        if (NetworkTime.time < abilityReadyAt) return false;

        AbilityDefinition ability = operatordef.Ability;
        if (!ability.ServerExecute(player)) return false;

        abilityReadyAt = NetworkTime.time + operatordef.Ability.Cooldown;
        return true;
    }


    

}
