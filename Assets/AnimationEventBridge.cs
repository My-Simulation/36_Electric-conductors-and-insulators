using UnityEngine;

public class AnimationEventBridge : MonoBehaviour
{
    public Activity_Tyndall activity; // Reference to the Activity_Tyndall script

    // Methods to be called by animation events
    public void OnSugarAnimationFinish() => activity.OnSugarAnimationFinish();
    public void OnMilkAnimationFinish() => activity.OnMilkAnimationFinish();
    public void OnSoilAnimationFinish() => activity.OnSoilAnimationFinish();
    public void OnTorchSugarAnimationFinish() => activity.OnTorchSugarAnimationFinish();
    public void OnTorchMilkAnimationFinish() => activity.OnTorchMilkAnimationFinish();
    public void OnTorchSoilAnimationFinish() => activity.OnTorchSoilAnimationFinish();

    
}