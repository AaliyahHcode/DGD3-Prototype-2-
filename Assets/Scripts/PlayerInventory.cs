using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class PlayerInventory : MonoBehaviour
{
    public int maxFood = 5;
    public int maxSticks = 5;

    //current inventory
    public int food = 0;
    public int sticks = 0;

    public EnergyPlayer energyPlayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void CollecttheFood(FoodPeenieWallie foodcollectible)
    {
        if (food >= maxFood)
        {
            Debug.Log("full inventory! Mah guh buss bredda");
            return;
        }

        food++; //add food item

        energyPlayer.AddEnergytoPlayer(foodcollectible.energyRestored); //restore energy

        Destroy(foodcollectible.gameObject); //remove food from scene
        Debug.Log("Food in inventory");

    }

    public void CollecttheStick(Stick stickcollectible)
    {
        if (sticks >= maxSticks)
        {
            Debug.Log("That's enough sticks!");
            return;
        }
        sticks++;
        Destroy(stickcollectible.gameObject); //remove food from scene
        Debug.Log("Stick in inventory");
    }
}
