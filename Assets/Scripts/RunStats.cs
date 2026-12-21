using UnityEngine;

[CreateAssetMenu(fileName = "RunStats", menuName = "Custom/RunStats")]
public class RunStats : ScriptableObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float distanceTraveled = 0f;
    public float damage = 0f;

    public int money = 0;
}
