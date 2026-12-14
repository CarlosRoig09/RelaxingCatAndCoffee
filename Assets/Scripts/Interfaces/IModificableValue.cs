using Unity.VisualScripting;
using UnityEngine;
public  abstract class ModificableValue : GameBehaviour
{
    public int Value { get=> modValue; set=> modValue = value; }
    protected int modValue;
    public int StartValue { get => startValue; }
    [SerializeField]
    protected int startValue = 0;

    protected override void StartBehaviour()
    {
        modValue = startValue;
    }
   
    public virtual void ModifyValue(int mod)
    {
        Value += mod;
    }

    public int GetValue() { return Value; }
}

