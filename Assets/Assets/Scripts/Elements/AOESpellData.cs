using UnityEngine;

[CreateAssetMenu(fileName = "AOESpellData", menuName = "Scriptable Objects/AOESpellData")]
public class AOESpellData : BaseSpellData
{
    [SerializeField][Min(0f)] private float m_radius;

    public float radius => m_radius;
}
