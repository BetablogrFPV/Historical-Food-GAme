using System;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UI_Inventory : MonoBehaviour
{
    private Inventory inventory;
    public UnityEngine.UI.Image slot_1;
    public UnityEngine.UI.Image slot_2;
    public UnityEngine.UI.Image slot_3;
    public UnityEngine.UI.Image slot_4;
    public UnityEngine.UI.Image slot_5;
    public UnityEngine.UI.Image slot_6;
    public UnityEngine.UI.Image slot_7;
    public UnityEngine.UI.Image slot_8;
    public UnityEngine.UI.Image slot_9;
    public UnityEngine.UI.Image slot_10;
    public UnityEngine.UI.Image slot_11;
    public UnityEngine.UI.Image slot_12;

    public CanvasRenderer hotbar_1;
    public CanvasRenderer hotbar_2;
    public CanvasRenderer hotbar_3;
    public CanvasRenderer hotbar_4;
    public int size;
    public Item[] inv;
    public UnityEngine.UI.Image[] slots;

    void Awake()
    {
        size = Inventory.size;
        Debug.Log(inventory.GetArray());
        Debug.Log(inventory.GetArray().Length);
        slot_1 = GameObject.FindGameObjectWithTag("slot1").GetComponent<UnityEngine.UI.Image>();
        slot_2 = GameObject.FindGameObjectWithTag("slot2").GetComponent<UnityEngine.UI.Image>();
        slot_3 = GameObject.FindGameObjectWithTag("slot3").GetComponent<UnityEngine.UI.Image>();
        slot_4 = GameObject.FindGameObjectWithTag("slot4").GetComponent<UnityEngine.UI.Image>();
        slot_5 = GameObject.FindGameObjectWithTag("slot5").GetComponent<UnityEngine.UI.Image>();
        slot_6 = GameObject.FindGameObjectWithTag("slot6").GetComponent<UnityEngine.UI.Image>();
        slot_7 = GameObject.FindGameObjectWithTag("slot7").GetComponent<UnityEngine.UI.Image>();
        slot_8 = GameObject.FindGameObjectWithTag("slot8").GetComponent<UnityEngine.UI.Image>();
        slot_9 = GameObject.FindGameObjectWithTag("slot9").GetComponent<UnityEngine.UI.Image>();
        slot_10 = GameObject.FindGameObjectWithTag("slot10").GetComponent<UnityEngine.UI.Image>();
        slot_11 = GameObject.FindGameObjectWithTag("slot11").GetComponent<UnityEngine.UI.Image>();
        slot_12 = GameObject.FindGameObjectWithTag("slot12").GetComponent<UnityEngine.UI.Image>();

        slots = new UnityEngine.UI.Image[] { slot_1, slot_2, slot_3, slot_4, slot_5, slot_6, slot_7, slot_8, slot_9, slot_10, slot_11, slot_12 };
        // Source - https://stackoverflow.com/a/46070762
        // Posted by Eduard Lepner, modified by community. See post 'Timeline' for change history
        // Retrieved 2026-11-29, License - CC BY-SA 4.0

        Item[] tmp = new Item[inventory.GetArray().Length];
        inventory.GetArray().CopyTo(tmp, 0);
        inv = new Item[inventory.GetArray().Length];
        for (int i = 0; i < inventory.GetArray().Length; i++)
        {
            inv[i] = tmp[i];
        }
    }

    void Update()
    {
        RefreshInventoryItems();
    }

    public void SetInventory(Inventory inventory)
    {
        this.inventory = inventory;
    }

    public void RefreshInventoryItems()
    {
        if (inv != null)
        {
            for (int i = 0; i < inventory.GetArray().Length; i++)
            {
                if (inv[i] != null)
                {
                    slots[i].sprite = inv[i].GetSprite();
                    var tempColor = slots[i].color;
                    tempColor.a = 1f;
                    slots[i].color = tempColor;

                    Debug.Log("Slot " + i + ": " + inv[i]);
                }
                if (inv[i] == null)
                {
                    slots[i].sprite = null;
                    var tempColor = slots[i].color;
                    tempColor.a = 0f;
                    slots[i].color = tempColor;
                }
            }
        }
    }

    public UnityEngine.UI.Image[] GetSlots()
    {
        return slots;
    }
}
