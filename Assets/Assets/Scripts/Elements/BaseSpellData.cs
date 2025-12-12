using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "BaseSpellData", menuName = "Scriptable Objects/BaseSpellData")]
public class BaseSpellData : ScriptableObject
{
    [SerializeField] private string m_spellName;
    [SerializeField] private GameObject m_visualEffect;
    [SerializeField] private ElementType[] m_coombinations;

    [SerializeReferenceDropdown]
    [SerializeReference] private IEffect m_iEffect;

    public string spellName => m_spellName;

    public GameObject visualEffect => m_visualEffect;

    public IReadOnlyList<ElementType> coombinations => m_coombinations;

    private void OnValidate()
    {
        if (m_coombinations?.Length >3)
        {
            m_coombinations = m_coombinations.Take(3).ToArray();
        }
    }
}
