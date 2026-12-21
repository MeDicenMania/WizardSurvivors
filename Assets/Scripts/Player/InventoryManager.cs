using System.Collections.Generic;
using UnityEngine;
using System.Collections;

using UnityEngine.UI;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    public List<SpellSystem> spellSlots = new List<SpellSystem>(4);
    public List<PassiveItem> passiveItemSlots = new List<PassiveItem>(6);

    public List<Image> spellIconsUI = new List<Image>(4);
    public List<Image> passiveitemconsUI = new List<Image>(6);

    public int[] spellLevels = new int [6];
    public int[] passiveItemsLevels = new int [6];

    const int PassiveStart = 0;
    const int PassiveCount = 2;
    const int ActiveStart = 2;
    const int ActiveCount = 2;

    static readonly KeyCode[] ActiveKeys = { KeyCode.Q, KeyCode.E };                  //TERMINAR DE DEFINIR EL COMPORTAMIENTO DE CADA LISTA Y COMO SE DEFINE CADA INDICE/LISTA TIENE QUe estar limitado


    [System.Serializable]
    public class SpellUpgrade
    {
        public int spellUpgradeIndex;

        public GameObject initialWeapon;
        public SpellsScriptableObjects spellsData;
    }
    [System.Serializable]
    public class PasiveItemUpgrade
    {
        public int passiveItemIndex;

        public GameObject initialItem;
        public PassiveItemScriptableObject passiveItemsData;

    }
    [System.Serializable]
    public class UpgradeUI
    {
        public TextMeshProUGUI upgradeTextUI;
        public TextMeshProUGUI upgradeDescriptionUI;
        public Image upgradeIcon;
        public Button upgradeButton;

    }
    [Header("Level Up Options")]
    public List<SpellUpgrade> spellUpgradeOptions = new List<SpellUpgrade>();
    public List<PasiveItemUpgrade> passiveItemsUpgradeOptions = new List<PasiveItemUpgrade>();
    public List<UpgradeUI> upgradeOptions = new List<UpgradeUI>();
    [Header("Spell progression data")]
    [SerializeField] private SpellSkillTree spellSkillTree;
    [SerializeField] private SpellPurchaseGraph spellPurchaseGraph;

    PlayerStats stats;

    //Upgrade history 
    [Header("Upgrade history")]
    [SerializeField] private TextMeshProUGUI upgradeNameText;
    [SerializeField] private TextMeshProUGUI upgradeDescriptionText;


    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        EnsureSlots(spellSlots, 4);
        EnsureSlots(passiveItemSlots, 6);
        EnsureSlots(spellIconsUI, 4);
        EnsureSlots(passiveitemconsUI, 6);
    }

    public int GetFreeSlot(SpellType type)
    {
        int start = type == SpellType.Passive ? PassiveStart : ActiveStart;
        int count = type == SpellType.Passive ? PassiveCount : ActiveCount;

        for (int i = start; i < start + count; i++)
        {
            if (spellSlots[i] == null) return i;
        }
        return -1; // grupo lleno
    }
    public bool HasFreeSlot(SpellType type)
    {
        return GetFreeSlot(type) != -1;
    }
    bool IsOwned(SpellsScriptableObjects data)
    {
        foreach (SpellSystem s in spellSlots)
        {
            if (s != null && s.spellData == data) return true;
        }
        return false;
    }

    private static void EnsureSlots<T>(List<T> slots, int count) where T : class
    { while (slots.Count < count) slots.Add(null); }
    public bool CanReceivePurchasedItem(GameObject itemPrefab)
    {
        if (itemPrefab == null)
            return false;

        PassiveItem newItem = itemPrefab.GetComponent<PassiveItem>();

        if (newItem == null || newItem.passiveItemData == null)
            return false;

        int newID = newItem.passiveItemData.UpgradeID;

        // Comprobar si ya tenemos exactamente esta mejora.
        for (int i = 0; i < passiveItemSlots.Count; i++)
        {
            PassiveItem currentItem = passiveItemSlots[i];

            if (currentItem == null || currentItem.passiveItemData == null)
                continue;

            int currentID = currentItem.passiveItemData.UpgradeID;

            if (currentID == newID)
            {
                Debug.Log("Ya tenés esta mejora: " +
                    currentItem.passiveItemData.Name);

                return false;
            }

            // Comprobar si la nueva mejora es el siguiente nivel.
            GameObject nextPrefab = currentItem.passiveItemData.NextLevelPrefab;

            if (nextPrefab == null)
                continue;

            PassiveItem nextItem = nextPrefab.GetComponent<PassiveItem>();

            if (nextItem == null || nextItem.passiveItemData == null)
                continue;

            if (nextItem.passiveItemData.UpgradeID == newID)
            {
                return true;
            }
        }

        // Es una mejora nueva: buscar espacio.
        for (int i = 0; i < passiveItemSlots.Count; i++)
        {
            if (passiveItemSlots[i] == null)
                return true;
        }

        return false;
    }
    public bool TryAddPurchasedItem(GameObject itemPrefab)
    {
        if (itemPrefab == null)
            return false;
        PassiveItem newItem = itemPrefab.GetComponent<PassiveItem>();

        if (newItem == null || newItem.passiveItemData == null)
            return false;
        int newID = newItem.passiveItemData.UpgradeID; 

        for (int i = 0; i < passiveItemSlots.Count; i++)
        {
            PassiveItem currentItem = passiveItemSlots[i];

            if (currentItem == null || currentItem.passiveItemData == null)
                continue;

            int currentID = currentItem.passiveItemData.UpgradeID;
              GameObject nextPrefab = currentItem.passiveItemData.NextLevelPrefab;

            if (nextPrefab == null)
                continue;

            PassiveItem nextItem = nextPrefab.GetComponent<PassiveItem>();

            if (nextItem == null || nextItem.passiveItemData == null)
                continue;
            int nextID = nextItem.passiveItemData.UpgradeID;

            if (nextID == newID)
            {
                Debug.Log(
                    "REEMPLAZANDO: " +
                    currentItem.passiveItemData.Name +
                    " -> " +
                    newItem.passiveItemData.Name +
                    " en slot " + i
                );

                GameObject upgradedObject = Instantiate(itemPrefab,transform.position,Quaternion.identity,transform);
                PassiveItem upgradedItem = upgradedObject.GetComponent<PassiveItem>();

                                              // sE reemplaza el item en el mismo slot digamos.
                AddPassiveItem(i, upgradedItem);

              
                Destroy(currentItem.gameObject);

                return true;
            }
        }

      

        for (int i = 0; i < passiveItemSlots.Count; i++)        //aca busca un slot vacio si es que no se remplaz ants
        {
            if (passiveItemSlots[i] == null)
            {
                GameObject newObject = Instantiate(itemPrefab,transform.position, Quaternion.identity,transform);

              AddPassiveItem(i, newObject.GetComponent<PassiveItem>());

                return true;
            }
        }


        return false;
    }

    private GameObject FindSpellPrefab(SpellsScriptableObjects data)
    {
        foreach (SpellUpgrade option in spellUpgradeOptions)
            if (option != null && option.spellsData == data) return option.initialWeapon;
        return null;
    }
    public void AddSpell(int slot, SpellSystem newSpell)     //añade un nuevo hechizo a tu inventario/arsenal qsy
    {
        Debug.Log($"AddSpell: {newSpell.name}, tipo {newSpell.spellData.SpellType}, slot {slot}");
        EnsureSlots(spellSlots, 4);
        EnsureSlots(spellIconsUI, 4);
        if (slot < 0 || slot >= spellSlots.Count) return;
        spellSlots[slot] = newSpell;
        spellLevels[slot] = newSpell.spellData.Level;
        spellIconsUI[slot].enabled = true;
        spellIconsUI[slot].sprite = newSpell.spellData.Icon;
        if (newSpell.spellData.SpellType == SpellType.Active && newSpell is ActiveSpellController active)
        {
            active.SetCastKey(ActiveKeys[slot - ActiveStart]);
        }
        if (GameManager.instance != null && GameManager.instance.ischoosingUpgrades)
        {
            GameManager.instance.EndLevelUp();
        }

    }
    
    public void AddPassiveItem(int slot,PassiveItem newItem)
    {
        EnsureSlots(passiveItemSlots, 6);
        EnsureSlots(passiveitemconsUI, 6);
        if (slot < 0 || slot >= passiveItemSlots.Count) return;
        passiveItemSlots[slot] = newItem;
        passiveItemsLevels[slot] = newItem.passiveItemData.Level;
        passiveitemconsUI[slot].enabled = true;
        passiveitemconsUI[slot].sprite = newItem.passiveItemData.Icon;

        if (GameManager.instance != null && GameManager.instance.ischoosingUpgrades)
        {
            GameManager.instance.EndLevelUp();
        }


    }

    public void levelUpSpell(int slot, int upgradeIndex)
    {

        if( spellSlots.Count > slot)
        {
            SpellSystem spell = spellSlots[slot];

            if (!spell.spellData.NextLevelPrefab)
            {
                Debug.LogError("nomorelevelslilbro");
                return;
            }

            GameObject upgradedSpell = Instantiate(spell.spellData.NextLevelPrefab,transform.position,Quaternion.identity);
            upgradedSpell.transform.SetParent(transform);
            AddSpell(slot, upgradedSpell.GetComponent<SpellSystem>());
            Destroy(spell.gameObject);
            spellLevels[slot] = upgradedSpell.GetComponent<SpellSystem>().spellData.Level;

            spellUpgradeOptions[upgradeIndex].spellsData = upgradedSpell.GetComponent<SpellSystem>().spellData;


            if (GameManager.instance != null && GameManager.instance.ischoosingUpgrades)
            {
                GameManager.instance.EndLevelUp();
            }
        }
    }
    public void levelUpItem(int slot, int upgradeIndex)
    {
        if (passiveItemSlots.Count > slot)
        {
            PassiveItem passiveItem = passiveItemSlots[slot];
            if (!passiveItem.passiveItemData.NextLevelPrefab)
            {
                Debug.LogError("nomorelevelslilbro");
                return;
            }

            GameObject upgradePassiveItem = Instantiate(passiveItem.passiveItemData.NextLevelPrefab, transform.position, Quaternion.identity);
            upgradePassiveItem.transform.SetParent(transform);
            AddPassiveItem(slot, upgradePassiveItem.GetComponent<PassiveItem>());
            Destroy(passiveItem.gameObject);
            passiveItemsLevels[slot] = upgradePassiveItem.GetComponent<PassiveItem>().passiveItemData.Level;

            passiveItemsUpgradeOptions[upgradeIndex].passiveItemsData = upgradePassiveItem.GetComponent<PassiveItem>().passiveItemData;


            if (GameManager.instance != null && GameManager.instance.ischoosingUpgrades)
            {
                GameManager.instance.EndLevelUp();
            }
        }
    }
    void ApllyUpgradeOptions()
    {

        List<SpellUpgrade> avaliableSpellUpgrades = new List<SpellUpgrade>(spellUpgradeOptions);
        List <PasiveItemUpgrade> avaliablePassiveItemsUpgrades = new List<PasiveItemUpgrade>(passiveItemsUpgradeOptions);

        avaliableSpellUpgrades.RemoveAll(option =>option != null &&option.spellsData != null &&!IsOwned(option.spellsData) &&!HasFreeSlot(option.spellsData.SpellType));

        Debug.Log($"Hechizos disponibles en el menú: {avaliableSpellUpgrades.Count}");
        foreach (var o in avaliableSpellUpgrades)
        {
            Debug.Log($"- {o.spellsData.Name} | index {o.spellUpgradeIndex} | next: {o.spellsData.NextLevelPrefab}");
        }

        foreach (var upgradeOption in upgradeOptions)
        {
            if(avaliableSpellUpgrades.Count == 0 && avaliablePassiveItemsUpgrades.Count == 0)
            {
                return;
            }

            int upgradeType;

            if(avaliableSpellUpgrades.Count == 0)
            {
                upgradeType = 2;
            }
            else if( avaliablePassiveItemsUpgrades.Count == 0)
            {
                upgradeType = 1;
            }
            else
            {
                upgradeType = Random.Range(1, 3);
            }
               

            if( upgradeType == 1)            //si la mejora es un arma 
            {
                SpellUpgrade choosenSpellUpgrade = avaliableSpellUpgrades[Random.Range(0, avaliableSpellUpgrades.Count)];

                avaliableSpellUpgrades.Remove(choosenSpellUpgrade);

                if(choosenSpellUpgrade != null)
                {
                    bool newSpell = false;

                    for(int i = 0; i < spellSlots.Count; i++)
                    {
                        if (spellSlots[i] != null && spellSlots[i].spellData == choosenSpellUpgrade.spellsData)
                        {
                            newSpell = false;
                            
                            if(!newSpell)
                            {
                                if (!choosenSpellUpgrade.spellsData.NextLevelPrefab)
                                {
                                    break;
                                }

                                upgradeOption.upgradeButton.onClick.AddListener(() => levelUpSpell(i,choosenSpellUpgrade.spellUpgradeIndex));


                                //ponemos descripcion y nombre
                                upgradeOption.upgradeDescriptionUI.text = choosenSpellUpgrade.spellsData.NextLevelPrefab.GetComponent<SpellSystem>().spellData.Description;
                                upgradeOption.upgradeTextUI.text = choosenSpellUpgrade.spellsData.NextLevelPrefab.GetComponent<SpellSystem>().spellData.Name;
                            }
                            break;

                        }
                        else
                        {
                            newSpell = true;
                        }
                    }
                    if (newSpell)
                    {
                        upgradeOption.upgradeButton.onClick.AddListener(() => stats.SpawnSpell(choosenSpellUpgrade.initialWeapon));
                        //aplicar descripcion y nombre iniciales
                        upgradeOption.upgradeDescriptionUI.text = choosenSpellUpgrade.spellsData.Description;
                        upgradeOption.upgradeTextUI.text = choosenSpellUpgrade.spellsData.Name;
                    }
                    upgradeOption.upgradeIcon.sprite = choosenSpellUpgrade.spellsData.Icon;
                }

            }
            else if (upgradeType == 2)
            {
                PasiveItemUpgrade choosePasiveItemUpgrade = avaliablePassiveItemsUpgrades[Random.Range(0, avaliablePassiveItemsUpgrades.Count)];

                avaliablePassiveItemsUpgrades.Remove(choosePasiveItemUpgrade);

                if(choosePasiveItemUpgrade != null)
                {
                    bool newPassiveItem = false;
                    for (int i = 0; i < passiveItemSlots.Count; i++)
                    {
                        if (passiveItemSlots[i] != null && passiveItemSlots[i].passiveItemData == choosePasiveItemUpgrade.passiveItemsData) 
                        {
                            newPassiveItem = false;
                            

                            if (!newPassiveItem)
                            {
                                if (!choosePasiveItemUpgrade.passiveItemsData.NextLevelPrefab)
                                {
                                    break;
                                }

                                upgradeOption.upgradeButton.onClick.AddListener(() => levelUpItem(i,choosePasiveItemUpgrade.passiveItemIndex));
                                upgradeOption.upgradeDescriptionUI.text = choosePasiveItemUpgrade.passiveItemsData.NextLevelPrefab.GetComponent<PassiveItem>().passiveItemData.Description;
                                upgradeOption.upgradeTextUI.text = choosePasiveItemUpgrade.passiveItemsData.NextLevelPrefab.GetComponent<PassiveItem>().passiveItemData.Name;
                            }
                            break;
                        }
                        else 
                        {

                            newPassiveItem = true;
                        }
                    }
                    if(newPassiveItem == true)
                    {
                        upgradeOption.upgradeButton.onClick.AddListener(() => stats.SpawnItem(choosePasiveItemUpgrade.initialItem));

                        upgradeOption.upgradeDescriptionUI.text = choosePasiveItemUpgrade.passiveItemsData.Description;
                        upgradeOption.upgradeTextUI.text = choosePasiveItemUpgrade.passiveItemsData.Name;

                    }
                    upgradeOption.upgradeIcon.sprite = choosePasiveItemUpgrade.passiveItemsData.Icon;
                }

            }
        }
    }
    void RemoveUpgradeOptions()
    {
        foreach(var upgradeOption in upgradeOptions)
        {
            upgradeOption.upgradeButton.onClick.RemoveAllListeners ();
        }
    }

    public void RemoveandApllyUI()
    {
        RemoveUpgradeOptions();
        ApllyUpgradeOptions();
    }

  
    public void ShowLastUpgrade()
    {
        if (stats == null || stats.UpgradeCount == 0)
        {
            upgradeNameText.text = "Sin mejoras";
            upgradeDescriptionText.text = "";
            return;
        }

        PlayerUpgradesList lastUpgrade =
            stats.GetUpgrade(stats.UpgradeCount - 1);

        upgradeNameText.text = lastUpgrade.upgradeName;
        upgradeDescriptionText.text = lastUpgrade.description;
    }


}

