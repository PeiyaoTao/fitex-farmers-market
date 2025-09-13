using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Inventory
{
    // Public fields
    public int numCarrotThingy;     // 1    
    public int numBluebean;         // 2
    public int numLittleGreens;     // 3
    public int numSpicyRadish;      // 4
    public int numCitrusBerry;      // 5
    public int numPurpleLettuce;    // 6
    public int numLeafySpinach;     // 7
    public int numFluffyClover;     // 8
    public int numSnakeRoot;        // 9
    public int numSquishyPumpkin;   // 10
    public int numWaterBerry;       // 11
    public int numLilacPea;         // 12
    public int numJumboGreens;      // 13
    public int numGhostFruit;       // 14
    public int numGoldenFruit;      // 15


    // Create a deep copy of this inventory
    public Inventory DeepCopy()
    {
        Inventory newInventory = new Inventory();

        newInventory.numCarrotThingy = numCarrotThingy;
        newInventory.numBluebean = numBluebean;
        newInventory.numLittleGreens = numLittleGreens;
        newInventory.numSpicyRadish = numSpicyRadish;
        newInventory.numCitrusBerry = numCitrusBerry;
        newInventory.numPurpleLettuce = numPurpleLettuce;
        newInventory.numLeafySpinach = numLeafySpinach;
        newInventory.numFluffyClover = numFluffyClover;
        newInventory.numSnakeRoot = numSnakeRoot;
        newInventory.numSquishyPumpkin = numSquishyPumpkin;
        newInventory.numWaterBerry = numWaterBerry;
        newInventory.numLilacPea = numLilacPea;
        newInventory.numJumboGreens = numJumboGreens;
        newInventory.numGhostFruit = numGhostFruit;
        newInventory.numGoldenFruit = numGoldenFruit;

        return newInventory;
    }

    // Create a string representation of the inventory object
    override
    public string ToString()
    {
        return $"Carrot Thingy: {numCarrotThingy}\nSpicy Radish: {numSpicyRadish}\nFluffy Clover: {numFluffyClover}\nPurple Lettuce: {numPurpleLettuce}\nGhost Fruit: {numGhostFruit}";
    }

    // Create a dictionary representation of the inventory object
    public Dictionary<string, int> ToDictionary()
    {
        Dictionary<string, int> inventoryDict = new Dictionary<string, int>();

        if (numCarrotThingy > 0)
            inventoryDict.Add("Carrot Thingy", numCarrotThingy);
        if (numBluebean > 0)
            inventoryDict.Add("Bluebean", numBluebean);
        if (numLittleGreens > 0)
            inventoryDict.Add("Little Greens", numLittleGreens);
        if (numSpicyRadish > 0)
            inventoryDict.Add("Spicy Radish", numSpicyRadish);
        if (numCitrusBerry > 0)
            inventoryDict.Add("Citrus Berry", numCitrusBerry);
        if (numPurpleLettuce > 0)
            inventoryDict.Add("Purple Lettuce", numPurpleLettuce);
        if (numLeafySpinach > 0)
            inventoryDict.Add("Leafy Spinach", numLeafySpinach);
        if (numFluffyClover > 0)
            inventoryDict.Add("Fluffy Clover", numFluffyClover);
        if (numSnakeRoot > 0)
            inventoryDict.Add("Snake Root", numSnakeRoot);
        if (numSquishyPumpkin > 0)
            inventoryDict.Add("Squishy Pumpkin", numSquishyPumpkin);
        if (numWaterBerry > 0)
            inventoryDict.Add("Water Berry", numWaterBerry);
        if (numLilacPea > 0)
            inventoryDict.Add("Lilac Pea", numLilacPea);
        if (numJumboGreens > 0)
            inventoryDict.Add("Jumbo Greens", numJumboGreens);
        if (numGhostFruit > 0)
            inventoryDict.Add("Ghost Fruit", numGhostFruit);
        if (numGoldenFruit > 0)
            inventoryDict.Add("Golden Fruit", numGoldenFruit);

        return inventoryDict;
    }

    // Get crop count
    public int GetCropCount(string cropName)
    {
        // Validate input parameters
        if (cropName == null)
        {
            Debug.LogError("Failed to get crop; cropName is null");
            return -1;
        }

        // Get the crop's count
        switch (cropName.ToLower().Replace(" ", ""))
        {
            case "carrotthingy":
                return numCarrotThingy;
            case "bluebean":
                return numBluebean;
            case "littlegreens":
                return numLittleGreens;
            case "spicyradish":
                return numSpicyRadish;
            case "citrusberry":
                return numCitrusBerry;
            case "purplelettuce":
                return numPurpleLettuce;
            case "leafyspinach":
                return numLeafySpinach;
            case "fluffyclover":
                return numFluffyClover;
            case "snakeroot":
                return numSnakeRoot;
            case "squishypumpkin":
                return numSquishyPumpkin;
            case "waterberry":
                return numWaterBerry;
            case "lilacpea":
                return numLilacPea;
            case "jumbogreens":
                return numJumboGreens;
            case "ghostfruit":
                return numGhostFruit;
            case "goldenfruit":
                return numGoldenFruit;
            default:
                Debug.LogError($"Failed to get crop; unknown crop name ({cropName})");
                return -1;
        }
    }

    // Add crop by name
    public bool AddCrop(string cropName, int quantity)
    {
        // Validate input parameters
        if (cropName == null || quantity <= 0)
        {
            Debug.LogError("Failed to add crop; cropName is null and/or quantity is <= 0");
            return false;
        }

        // Add to the crop count
        switch (cropName.ToLower().Replace(" ", ""))
        {
            case "carrotthingy":
                numCarrotThingy += quantity;
                return true;
            case "bluebean":
                numBluebean += quantity;
                return true;
            case "littlegreens":
                numLittleGreens += quantity;
                return true;
            case "spicyradish":
                numSpicyRadish += quantity;
                return true;
            case "citrusberry":
                numCitrusBerry += quantity;
                return true;
            case "purplelettuce":
                numPurpleLettuce += quantity;
                return true;
            case "leafyspinach":
                numLeafySpinach += quantity;
                return true;
            case "fluffyclover":
                numFluffyClover += quantity;
                return true;
            case "snakeroot":
                numSnakeRoot += quantity;
                return true;
            case "squishypumpkin":
                numSquishyPumpkin += quantity;
                return true;
            case "waterberry":
                numWaterBerry += quantity;
                return true;
            case "lilacpea":
                numLilacPea += quantity;
                return true;
            case "jumbogreens":
                numJumboGreens += quantity;
                return true;
            case "ghostfruit":
                numGhostFruit += quantity;
                return true;
            case "goldenfruit":
                numGoldenFruit += quantity;
                return true;
            default:
                Debug.LogError($"Failed to get crop; unknown crop name ({cropName})");
                return false;
        }
    }

    // Remove crop by name
    public bool RemoveCrop(string cropName, int quantity)
    {
        // Validate input parameters
        if (cropName == null || quantity <= 0)
        {
            Debug.LogError("Failed to remove crop; cropName is null and/or quantity is <= 0");
            return false;
        }

        // Remove the quantity to the crop
        switch (cropName.ToLower().Replace(" ", ""))
        {
            case "carrotthingy":
                if (numCarrotThingy < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numCarrotThingy -= quantity;
                return true;
            case "bluebean":
                if (numBluebean < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numBluebean -= quantity;
                return true;
            case "littlegreens":
                if (numLittleGreens < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numLittleGreens -= quantity;
                return true;
            case "spicyradish":
                if (numSpicyRadish < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numSpicyRadish -= quantity;
                return true;
            case "citrusberry":
                if (numCitrusBerry < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numCitrusBerry -= quantity;
                return true;
            case "purplelettuce":
                if (numPurpleLettuce < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numPurpleLettuce -= quantity;
                return true;
            case "leafyspinach":
                if (numLeafySpinach < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numLeafySpinach -= quantity;
                return true;
            case "fluffyclover":
                if (numFluffyClover < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numFluffyClover -= quantity;
                return true;
            case "snakeroot":
                if (numSnakeRoot < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numSnakeRoot -= quantity;
                return true;
            case "squishypumpkin":
                if (numSquishyPumpkin < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numSquishyPumpkin -= quantity;
                return true;
            case "waterberry":
                if (numWaterBerry < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numWaterBerry -= quantity;
                return true;
            case "lilacpea":
                if (numLilacPea < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numLilacPea -= quantity;
                return true;
            case "jumbogreens":
                if (numJumboGreens < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numJumboGreens -= quantity;
                return true;
            case "ghostfruit":
                if (numGhostFruit < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numGhostFruit -= quantity;
                return true;
            case "goldenfruit":
                if (numGoldenFruit < quantity)
                {
                    Debug.LogError("Failed to remove crop; quantity is greater than number of crop");
                    return false;
                }
                numGoldenFruit -= quantity;
                return true;
            default:
                Debug.LogError($"Failed to get crop; unknown crop name ({cropName})");
                return false;
        }
    }
}
