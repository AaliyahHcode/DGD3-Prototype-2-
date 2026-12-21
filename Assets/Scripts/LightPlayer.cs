using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightPlayer : MonoBehaviour
{
    public EnergyPlayer energyPlayer;
    public Light2D lightPlayer;
    //use a unit circle like how did for prototype 1
    public float minLightradius = 0.5f;
    public float maxLightradius = 5f;

    public float minIntensity = 0.1f;
    public float maxIntensity = 1f;

    // Update is called once per frame
    void Update()
    {
        float energypercentage = energyPlayer.currentenergy / energyPlayer.maxenergy; //how much energy does the firefly currently have

        float lightRadius = Mathf.Lerp(minLightradius, maxLightradius, energypercentage); //change size of light based on energy
        float lightIntensity = Mathf.Lerp(minIntensity, maxIntensity, energypercentage); //change brightness of light based on energy

        lightPlayer.pointLightOuterRadius = lightRadius; //changing the point th ethe light's radius
        lightPlayer.intensity = lightIntensity;
    }

    public void TurnOfftheLight()
    {
        lightPlayer.intensity = 0f;
        lightPlayer.pointLightOuterRadius = 0f;
    }

    
}
