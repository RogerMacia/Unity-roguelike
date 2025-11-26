using UnityEngine;

public class TurnManager
{
    public event System.Action OnTick;

    private int m_TurnCount;
    private int m_FoodAmount = 100;

    public TurnManager()
    {
        m_TurnCount = 1;
    }

    public void Tick()
    {
        OnTick?.Invoke();

        m_TurnCount += 1;
        Debug.Log("Current turn count : " + m_TurnCount);
    }
}
