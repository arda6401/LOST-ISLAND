using LostIsland.Core;
using LostIsland.Operators;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilityUI : MonoBehaviour
{
    private OperatorController operatorController;
    private float cooldownDuration;
    private bool isCooldownActive;

    [SerializeField] private Image Icon;
    [SerializeField] private Color DeActiveColor;
    [SerializeField] private Color ActiveColor;

    [SerializeField] private Image Bar;
    [SerializeField] private TextMeshProUGUI CountDownText;

    private AbilityDefinition ability;

    #region Lifecycle

    private void OnEnable()
    {
        LocalPlayerEvents.Spawned += BindLocalPlayer;
        LocalPlayerEvents.Despawned += UnbindLocalPlayer;

        if (LocalPlayerEvents.Current != null)
        {
            BindLocalPlayer(LocalPlayerEvents.Current);
        }
    }

    private void OnDisable()
    {
        LocalPlayerEvents.Spawned -= BindLocalPlayer;
        LocalPlayerEvents.Despawned -= UnbindLocalPlayer;
        UnbindLocalPlayer();
    }

    #endregion

    #region Player Binding

    private void BindLocalPlayer(Transform player)
    {
        UnbindOperator();
        operatorController = player.GetComponent<OperatorController>();

        if (operatorController == null) return;

        operatorController.StateChanged += OnStateChanged;

        var def = operatorController.OperatorDefinition;
        ability = def != null ? def.Ability : null;

        if (Icon != null)
        {
            Icon.sprite = ability != null ? ability.Icon : null;
            Icon.gameObject.SetActive(Icon.sprite != null);
        }
        OnStateChanged(operatorController.CurrentState);
    }

    private void UnbindLocalPlayer()
    {
        UnbindOperator();
    }

    private void UnbindOperator()
    {
        if (operatorController != null)
        {

            operatorController.StateChanged -= OnStateChanged;
        }

        operatorController = null;
        ability = null;
        //  ClearBar();
    }

    #endregion

    #region UI Updates

    private void OnStateChanged(AbilityState state)
    {
        if (Icon != null)
            Icon.color = state == AbilityState.Ready ? ActiveColor : DeActiveColor;
    }

    private void Update()
    {
        if (operatorController == null || ability == null) return;
        RefreshCooldown();
    }

    private void RefreshCooldown()
    {
        float remaining = 0f, total = 0f;

        switch (operatorController.CurrentState)
        {
            case AbilityState.Active:
                Icon.color = DeActiveColor;
                break;
            case AbilityState.Cooldown:
                remaining = operatorController.CooldownRemaning;
                total = ability.Cooldown;
                break;
        }

        if (Bar != null)
            Bar.fillAmount = total > 0f ? Mathf.Clamp01(remaining / total) : 0f;
        if (CountDownText != null)
            CountDownText.text = remaining > 0f ? remaining.ToString("F1") : string.Empty;
    }

    private void ClearBar()
    {
        if (Bar != null) Bar.fillAmount = 0f;
        if (CountDownText != null) CountDownText.text = string.Empty;
    }

    #endregion

    #region Actions

    public void UseAbility()
    {
        if (operatorController == null) return;
        operatorController.RequestUseAbility();
    }

    #endregion
}
