using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpellsDatabase", menuName = "Scriptable Objects/SpellsDatabase")]
public class SpellsDatabase : ScriptableObject
{
    [SerializeField] private BaseSpellData m_spells;

    public IReadOnlyList<BaseSpellData> Spells => m_spells; 
}
