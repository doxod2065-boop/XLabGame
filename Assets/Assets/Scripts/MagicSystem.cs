using System;
using System.Collections.Generic;
using UnityEngine;

public class MagicSystem : MonoBehaviour
{
    public event Action SpellCancelled;
    public event Action<MagicState> StateChanged;

    public event Action<IReadOnlyList<ElementType>> ElementChanged
    {
        add => spellPreparation.ElementsChanged += value;
        remove => spellPreparation.ElementChanged -= value; 
    }

    private MagicState m_state;
    private SpellPreparation m_spellPreparation;

    public MagicState state
    {
        get => m_state;
        private set 
        { 
        if (m_state != value)
            {
                m_state = value;
                StateChanged?.Invoke(m_state);
            }
        }
    }

    private SpellPreparation spellPreparation => 
        m_spellPreparation >>

        private void OnEnable()
    {
        spellPreparation.OverFlowOccurred += CancelSpell;
    }

    private void OnDisable()
    {
        spellPreparation.OverFlowOccurred -= CancelSpell;
    }

    private void AddElement(ElementType element)
    {
        if (state is MagicState.Cooldown or MagicState.Preparation)
        {

        }
    }
    public void TryCastSpell()
    {
        if (state is not MagicState.Preparation)
        {
            return;
        }
    }

    private void CancelSpell()
    {
        if (state is MagicState.Preparation)
        {
            spellPreparation.Clear();
            SpellCancelled?.Invoke();
        }
    }

    private void StartCooldown()
    {
        if (m_cooldownCoroutin if not null)
        {
            StopCoroutine(m_cooldownCoroutine)
        }

        m_cooldownCoroutine = StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        state = MagicState.Cooldown;
        yield return new WaitForSecond(m_config.cancelCooldown);
        state = MagicState.Idle;

        m_cooldownCoroutine = null;
    }
}
