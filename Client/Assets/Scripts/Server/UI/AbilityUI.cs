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

    private void BindLocalPlayer(Transform player)
    {
        UnbindOperator();
        operatorController = player.GetComponent<OperatorController>();

        if (operatorController == null) return;

        operatorController.AbilityStarted += OnAbilityStarted;
        operatorController.CooldownStarted += OnAbilityCooldownStarted;
        operatorController.AbilityReady += OnAbilityReady;

        var operatorDefinition = operatorController.OperatorDefinition;
        if (operatorDefinition != null && Icon != null)
        {
            Icon.sprite = operatorDefinition.Ability != null
                ? operatorDefinition.Ability.Icon
                : null;
            Icon.gameObject.SetActive(Icon.sprite != null);
        }

        cooldownDuration = operatorDefinition != null && operatorDefinition.Ability != null
            ? operatorDefinition.Ability.Cooldown
            : 0f;
        isCooldownActive = !operatorController.IsReady;
        RefreshCooldown();
    }

    private void UnbindLocalPlayer()
    {
        UnbindOperator();
    }

    private void UnbindOperator()
    {
        if (operatorController != null)
        {
            operatorController.AbilityStarted -= OnAbilityStarted;
            operatorController.AbilityStarted -= OnAbilityStarted;
            operatorController.AbilityReady -= OnAbilityReady;
        }

        operatorController = null;
        cooldownDuration = 0f;
        isCooldownActive = false;
        RefreshCooldown();
    }

    public void UseAbility()
    {
        if (operatorController == null) return;
        operatorController.RequestUseAbility();
    }

    private void OnAbilityStarted(float duration)
    {
        Debug.Log("ability started: " + duration);
        Icon.color = DeActiveColor;
        //RefreshCooldown();
    }
    private void OnAbilityCooldownStarted(float duration)
    {
        Debug.Log("ability cooldown started: " + duration);

        cooldownDuration = duration;
        isCooldownActive = true;
        RefreshCooldown();
    }

    private void OnAbilityReady()
    {
        isCooldownActive = false;
        RefreshCooldown();
    }

    private void Update()
    {
        if (operatorController == null) return;
        RefreshCooldown();
    }

    private void RefreshCooldown()
    {
        if (operatorController == null)
        {
            if (Bar != null) Bar.fillAmount = 0f;
            if (CountDownText != null) CountDownText.text = string.Empty;
            return;
        }

        float remaining = operatorController.CooldownRemaning;
        bool ready = operatorController.IsReady;

        if (Bar != null)
        {
            Bar.fillAmount = ready || cooldownDuration <= 0f
                ? 0f
                : Mathf.Clamp01(remaining / cooldownDuration);
        }

        if (CountDownText != null)
        {
            CountDownText.text = ready || remaining <= 0
                ? string.Empty
                : remaining.ToString("F1");
        }

        if (ready && isCooldownActive)
        {
            isCooldownActive = false;
            Icon.color = ActiveColor;
        }

    }
}
