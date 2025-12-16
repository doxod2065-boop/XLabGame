using UnityEngine;

public class SpellCaster
{
    private 

    public void Cast(BaseSpellData spell, Vector3 worldPosition)
    {
        if (!spell)
        {
            return;
        }

        switch (spell)
        {
            case SelfSpellData selfSpell: CastSelf(selfSpell); break;
            case TargetSpellData targetSpell: CastTarget(targetSpell, worldPosition); break;
            case NonTargetSpellData nonTargetSpell: CastNonTarget(nonTargetSpell); break;
            case AOESpellData aoeSpell:
                {
                    CastAOESpell(aoeSpell, aoeSpell.isTarget
                        ? worldPosition
                        : m_casterTransform.position);
                    break;
                }
        }
    }

    public void CastSelf(SelfSpellData spell)
    {

    }

    public void CastTarget(TargetSpellData spell, Vector3 worldPosition)
    {

    }

    public void CastNonTarget(NonTargetSpellData spell)
    {

    }

    public void CastAOE(AOESpellData spell, Vector3 worldPosition)
    {

    }
}
