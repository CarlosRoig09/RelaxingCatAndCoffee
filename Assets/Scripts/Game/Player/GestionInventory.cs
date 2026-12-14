using Interfaces;
using personalLibrary;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GestionInventory : GameBehaviour, IWaitTheEvent, IHaveTheEvent
{
    [SerializeField]
    private Inventory _inventory;
    private Inventory _cloneInventory;
    public EnumLibrary.TypeOfEvent EventType => EnumLibrary.TypeOfEvent.AddACofee;

    EnumLibrary.TypeOfEvent IHaveTheEvent.Type { get => EnumLibrary.TypeOfEvent.StopCofeeProduction; set => throw new System.NotImplementedException(); }

    public event IHaveTheEvent.IHaveTheEvent IHTEvent;

    public void MethodForEvent(object value)
    {
        AddCofee((CoffeeData)value);
    }

    // Start is called before the first frame update
    protected override void StartBehaviour()
    {
        _cloneInventory = Instantiate(_inventory);
        _cloneInventory.Cofees = new Queue<CoffeeData>();
        GameManager.Instance.SubscribeEvent(this);
    }

    private void AddCofee(CoffeeData cofeeData)
    {
        cofeeData.Energy = LevelManager.Instance.CurrentDifficulty.GetHealthRecoverByDrinkingCoffee();
            _cloneInventory.Cofees.Enqueue(cofeeData);
            UIManager.Instance.AddCofeeHUD();
        ComprobeCapacity();
    }

    private bool ComprobeCapacity()
    {
        if (_cloneInventory.Cofees.Count < _cloneInventory.Limit)
        {
            IHTEvent(false);
            return true;
        }
        else
        {
            IHTEvent(true);
            return false;
        }
    }

    public void UseCofee()
    {
        if (_cloneInventory.Cofees.Count > 0)
        {
            AudioManager.instance.Play("cofeeDrink");
            LevelManager.Instance.ModifyEnergy(_cloneInventory.Cofees.Peek().Energy);
            var destroyCofee = _cloneInventory.Cofees.Dequeue();
            Destroy(destroyCofee);
            UIManager.Instance.RemoveCofeeHUD();
            ComprobeCapacity();
        }
    }
}
