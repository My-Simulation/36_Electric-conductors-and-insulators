using UnityEngine;
public class Item : MonoBehaviour
{
    [SerializeField] private int seqVal;
    public int GetSequenceValue()
    {
        return seqVal;
    }
}