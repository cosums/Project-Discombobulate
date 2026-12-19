using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the current level state of the player throughout the game
/// The player needs to collect Lore Items for each level/section in order to progress
/// </summary>
public class LoreItemManager : MonoBehaviour
{
    int currentGroupIndex = 0;
    [SerializeField] private List<ItemGroup> itemGroups = new List<ItemGroup>();

    public static LoreItemManager Instance;

    public static Action OnCollectionChanged; // calls when player unlocks a new lore item
    public static Action<string> OnCollectionCompleted = (string itemGroupName) => { };

    /// <summary>
    /// Each level has a list of lore items that need to be collected
    /// </summary>
    [Serializable]
    public class ItemGroup
    {
        public string name;
        public List<LoreItemData> items = new List<LoreItemData>();
        [NonSerialized] public HashSet<LoreItemData> collected = new HashSet<LoreItemData>();

        public bool IsComplete => collected.Count >= items.Count;
    }

    public List<String> GetItemGroupNames()
    {
        // how come there aint no map function
        List<String> names = new List<String>();
        foreach(ItemGroup g in itemGroups)
        {
            names.Add(g.name);
        }
        return names;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;


        AssignItemDataGroupNumbers();
    }

    /// <summary>
    /// Each <see cref="LoreItemData"/> has a itemGroup int representing the item group they are apart of
    /// Based on the itemGroups, assign the correct group number to the item data
    /// </summary>
    private void AssignItemDataGroupNumbers()
    {
        for (int i = 0; i < itemGroups.Count; i++)
        {
            foreach (LoreItemData loreItem in itemGroups[i].items)
            {
                loreItem.groupIndex = i;
            }
        }
    }

    /// <summary>
    /// Try to collect lore item and mark it as collected.
    /// Check for level completion after.
    /// </summary>
    /// <param name="loreItem"></param>
    /// <returns></returns>
    public bool Collect(LoreItemData loreItem)
    {
        if (!CanCollect(loreItem)) return false;

        // add item to collected hash set
        var collected = itemGroups[loreItem.groupIndex].collected;
        collected.Add(loreItem); 

        Debug.Log($"Collected {loreItem.name} from {itemGroups[loreItem.groupIndex].name}");

        OnCollectionChanged?.Invoke();
        TryIncrementGroupIndex();

        return true;
    }

    /// <summary>
    /// Checks if the lore item can be collected.
    /// Cannot collect if groupIndex doesn't match or item has been collected already
    /// </summary>
    /// <param name="loreItem"></param>
    /// <returns></returns>
    public bool CanCollect(LoreItemData loreItem)
    {
        int groupIndex = loreItem.groupIndex;

        if (groupIndex != currentGroupIndex)
        {
            Debug.Log($"Can't collect {loreItem.name} yet! {loreItem.groupIndex}, {currentGroupIndex}");
            return false;
        }

        var collected = itemGroups[groupIndex].collected;

        if (collected.Contains(loreItem))
        {
            Debug.Log($"{loreItem.name} has already been collected!");
            return false;
        }

        return true;
    }

    /// <summary>
    /// Check if player has collected a specific lore item
    /// </summary>
    /// <param name="loreItem"></param>
    /// <returns></returns>
    public bool HasCollected(LoreItemData loreItem)
    {
        for (int i = 0; i < itemGroups.Count; i++)
        {
            if (itemGroups[i].collected.Contains(loreItem))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Checks if the current group is complete, and moves on to the next group if so.
    /// </summary>
    /// <returns>true if successful, false otherwise</returns>
    public bool TryIncrementGroupIndex()
    {
        if(itemGroups[currentGroupIndex].IsComplete)
        {
            OnCollectionCompleted.Invoke(itemGroups[currentGroupIndex].name);
            currentGroupIndex++;
            return true;
        } 
        else
        {
            // Debug.Log("Collection " + itemGroups[currentGroupIndex].name + " not complete. " + itemGroups[currentGroupIndex].collected.Count  + " out of " + itemGroups[currentGroupIndex].items.Count);
            return false;
        }
    }
}
