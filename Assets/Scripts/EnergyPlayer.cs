using UnityEngine;

public class EnergyPlayer : MonoBehaviour
{
    public float maxenergy = 100f;
    public float currentenergy = 100f;
    public float drainRate = 2f;
   
    // Update is called once per frame
    void Update()
    {
        currentenergy -= drainRate * Time.deltaTime; //slowly drain over time
        currentenergy = Mathf.Clamp(currentenergy, 0f, maxenergy); //don't gp below zero

        if(currentenergy <= 0f) //Has the player ran out of energy?
        {
            Debug.Log("Peenie Wallie has no more power...sigh loser");
        }
    }

    public void AddEnergytoPlayer(float amount)
    {
        currentenergy += amount; //increase player energy
        currentenergy = Mathf.Clamp(currentenergy, 0f, maxenergy); //dont go above max
    }
}
