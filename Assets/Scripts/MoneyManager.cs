using UnityEngine;
using TMPro;
public class MoneyManager : MonoBehaviour
{
    public TMP_Text moneyText;
    public int money;
    public void GetMoney()
    {
        money++;
        Debug.Log("caching");

    }
    void Update()
    {
        moneyText.text = "$" + money.ToString();
    }
}
