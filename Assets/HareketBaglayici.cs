using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HareketBaglayici : MonoBehaviour
{
    void Awake()
    {
        var system = GetComponent<LocomotionSystem>();
        var moveProvider = GetComponent<ContinuousMoveProviderBase>();
        if (system != null && moveProvider != null)
            moveProvider.system = system;
    }
}