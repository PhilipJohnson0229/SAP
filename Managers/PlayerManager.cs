using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour, ISaveManager
{
    public static PlayerManager instance;
    public Player player;

    public int currency;
    public bool canMove = true;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(instance.gameObject);
        }
        else
        {
            instance = this;
        }
            
    }

    private void Start()
    {
        //for testing
        currency += 458;
    }
    public bool HaveEnoughMoney(int _price)
    {
        if (_price > currency)
        {
            Debug.Log("Not enough money");
            return false;
        }

        currency = currency - _price;
        return true;
    }

    public int GetCurrency() => currency;

    public void LoadData(GameData _data)
    {
        this.currency = _data.currency;
    }

    public void SaveData(GameData _data)
    {
        _data.currency = this.currency;
    }

    public void HaltPlayerMovement()
    {
        canMove = false;
        player.StateMachine.ChangeState(player.IdleState);
    }

    public void ResumePlayerMovement() => canMove = true;
}
