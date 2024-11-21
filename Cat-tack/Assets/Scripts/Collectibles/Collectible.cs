using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Collectible
{
    // Properties to hold the symbol and colour of the collectible
    public string Symbol { get; private set; }
    public string Colour { get; private set; }

    // Abstract method to define the collection behaviour
    public abstract void Collect();

    // Method to set the symbol and colour attributes
    public void SetAttributes(string symbol, string colour)
    {
        Symbol = symbol;
        Colour = colour;
    }

    // Optional: A method to display the collectible's attributes (for debugging or UI)
    public override string ToString()
    {
        return $"Collectible - Symbol: {Symbol}, Colour: {Colour}";
    }
}

