using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    private int money = 500;


    public void AddMoney(int amount)
    {
        money += amount;
        Debug.Log("Money added: " + amount + ". Total money: " + money);
    }

    public bool SpendMoney(int amount)
    {
        if (amount > money)
        {
            Debug.Log("Not enough money to spend: " + amount);
            return false;
        }
        money -= amount;
        Debug.Log("Money spent: " + amount + ". Remaining money: " + money);
        return true;
    }


}
