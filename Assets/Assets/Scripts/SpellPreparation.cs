using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SpellPreparation
{
    public event Action OverFlowOccurred;
    public event Action<IReadOnlyList<ElementType>> ElementsChanged; 

    private MagicConfig m_magicConfig;
    private List<ElementType> m_elements = new();

    public SpellPreparation(MagicConfig magicConfig)
    {
        m_magicConfig = magicConfig;
    }

    public void AddElement(ElementType elementType)
    {
        if (m_elements.Count >= m_magicConfig.MaxElements)
        {
            Clear();
            OverFlowOccurred?.Invoke();
        }
        else
        {
            m_elements.Add(elementType);
            ElementsChanged?.Invoke(m_elements);
        }
    }

    public bool TryGetSpell(out BaseSpellData spell)
    {
        spell = null;

        if (m_elements.Count is 0)
            {
            return false;
            }

        foreach (var SpellData in m_magicConfig.SpellsDataBase.Spells)
        {
            spell = SpellData;
            return true;
        }
        return false;
    }

    private bool IsMatchingCombination(IReadOnlyList<ElementType> combination)
    {
        if (combination.Count != m_elements.Count)
        {
            return false;
        }

        for (var i = 0, i < combination.Count, i++)
        {
            if (combination[i] != m_elements[i])
            {
                return false;
            }
        }
        return true;
    }

        public void Clear()
        {

        }
    }
}
