using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChangeFontPower : MonoBehaviour
{
    public TMP_Text textMeshPro; // Reference to the TMP_Text component
    public float minPowerValue = 0.1f; // Minimum power value
    public float maxPowerValue = 1.0f; // Maximum power value
    public float oscillationSpeed = 1.0f; // Speed of the oscillation

    private float currentPowerValue; // Current power value

    void Start()
    {
        // Ensure TMP_Text component is attached
        if (textMeshPro == null)
        {
            textMeshPro = GetComponent<TMP_Text>();
        }

        // Initialize the current power value
        currentPowerValue = minPowerValue;
    }

    void Update()
    {
        // Oscillate the power value between minPowerValue and maxPowerValue
        currentPowerValue = Mathf.PingPong(Time.time * oscillationSpeed, maxPowerValue - minPowerValue) + minPowerValue;

        // Update the power value on the material
        SetPowerValue(currentPowerValue);
    }

    public void SetPowerValue(float newPowerValue)
    {
        // Ensure the material uses the correct shader (e.g., TextMeshPro's standard shader)
        if (textMeshPro != null)
        {
            // Access the material of the TextMeshPro component
            Material material = textMeshPro.fontMaterial;

            // Set the desired property. Here we use "_OutlineWidth" as an example:
            material.SetFloat(ShaderUtilities.ID_GlowPower, newPowerValue);

            // Apply the changes
            textMeshPro.UpdateMeshPadding();
        }
    }
}
