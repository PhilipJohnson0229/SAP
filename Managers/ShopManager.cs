using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Cinemachine;

public class ShopManager : DialogueManager
{
    public List<ItemObject> weapons;
    public Transform currentShopItem;
    public Transform startingCamPosition;
    public GameObject shopItemInfo;
    public Button buyButton;
    public bool cameraTranslating;

    public int alreadyOwned, 
        notEnoughMoney, 
        thankYouForYourPurchase, 
        youCantAffordThat;

    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemPriceText;
    private TextMeshProUGUI itemDamageText;

    public Player player;

    public float itemCamraDistance;

    public Vector3 playerCamsStartingPos;
    public Quaternion playerCamsStartingRot;
    public CinemachineVirtualCamera virtualCamera;

    public override void InitiateDialogue()
    {
        base.InitiateDialogue();
        player = PlayerManager.instance.player;
        dialogueCamera.transform.position = startingCamPosition.position;
        currentDialogue = currentNPC.dialogues[0];
        if (currentDialogue.hasOptions)
        {
            // Display options panel
            optionsPanel.SetActive(true);
            acceptButton.onClick.RemoveAllListeners();
            declineButton.onClick.RemoveAllListeners();

            acceptButton.onClick.AddListener(() => AcceptOption(currentDialogue));
            declineButton.onClick.AddListener(() => DeclineOption(currentDialogue));
        }
    }

    private void OpenShop()
    {
        Debug.Log("called open shop");
        AudioManager.instance.PlaySFX(7, null);
        // Set up the shop UI and display available items
        LoadNextDialogue(1);
        // Set up the item info display
        shopItemInfo.SetActive(true);
        itemNameText = shopItemInfo.transform.Find("Name").GetComponent<TextMeshProUGUI>();
        itemPriceText = shopItemInfo.transform.Find("Price").GetComponent<TextMeshProUGUI>();
        itemDamageText = shopItemInfo.transform.Find("DamageAmount").GetComponent<TextMeshProUGUI>();

        // Check if there are any weapons available
        if (weapons.Count > 0)
        {
            // Focus the camera on the first item in the list
            currentShopItem = weapons[0].transform;

            // Translate the camera forward to focus on the first item
            Transform camTransform = currentShopItem.GetComponent<ItemObject>().camPos;
            Vector3 targetPosition = camTransform.position;
            dialogueCamera.transform.rotation = camTransform.rotation;
            virtualCamera.LookAt = currentShopItem.GetComponent<ItemObject>().camTarg;
            StartCoroutine(TranslateCamera(targetPosition));
        }
    }

    private void Update()
    {
        // Check if the shop is open and there are weapons available
        if (shopItemInfo.activeSelf && weapons.Count > 0)
        {
            // Handle arrow key navigation
            DisplayItemInfo(currentShopItem.gameObject.GetComponent<ItemObject>());
            if (!cameraTranslating)
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                {
                    // Move to the item on the left
                    NavigateToItem(0, -1);
                }
                else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                {
                    // Move to the item on the right
                    NavigateToItem(0, 1);
                }
                else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                {
                    // Move to the item above
                    NavigateToItem(-1, 0);
                }
                else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                {
                    // Move to the item below
                    NavigateToItem(1, 0);
                }
            }
        }
    }

    private void DisplayItemInfo(ItemObject item)
    {
        // Display the item information in the shop item info UI
        itemNameText.text = item.GetData().itemName;
        itemPriceText.text = "Price: $" + item.GetData().buyerValue;
        //itemDamageText.text = "Damage: " + item.GetData()..ToString();
        shopItemInfo.SetActive(true);
    }

    public void BuyItem()
    {
        
        AudioManager.instance.PlaySFX(7, null);
        int buyerValue = currentShopItem.GetComponent<ItemObject>().GetData().buyerValue;
        Debug.Log(buyerValue);
        if (PlayerManager.instance.HaveEnoughMoney(buyerValue))
        {
            
            Inventory.instance.AddItem(currentShopItem.GetComponent<ItemObject>().GetData());
     
            LoadNextDialogue(thankYouForYourPurchase);
        }
        else
        {
            LoadNextDialogue(youCantAffordThat);
        }
    }

    private void AcceptOption(Dialogue dialogue)
    {
        // Trigger the accept method specified in the dialogue
        if (!string.IsNullOrEmpty(dialogue.acceptMethod))
        {
            gameObject.SendMessage(dialogue.acceptMethod);
        }

        AudioManager.instance.PlaySFX(7, null);
    }

    private void DeclineOption(Dialogue dialogue)
    {
        // Trigger the decline method specified in the dialogue
        if (!string.IsNullOrEmpty(dialogue.declineMethod))
        {
            gameObject.SendMessage(dialogue.declineMethod);
        }
        else
        {
            EndDialogue();
        }

        AudioManager.instance.PlaySFX(7, null);
    }

    public override void EndDialogue()
    {
        shopItemInfo.SetActive(false);
        dialogueCamera.gameObject.GetComponent<CinemachineVirtualCamera>().LookAt = null;
        dialogueCamera.transform.position = startingCamPosition.position;
        dialogueCamera.transform.rotation = startingCamPosition.rotation;

        player.Cam.ResetCamPos();
        base.EndDialogue();
    }

    private void NavigateToItem(int rowOffset, int columnOffset)
    {
        LoadNextDialogue(1);

        int currentIndex = weapons.IndexOf(currentShopItem.GetComponent<ItemObject>());
        int numRows = 2; // Number of rows in the grid
        int numColumns = 4; // Number of columns in the grid

        int currentRow = currentIndex / numColumns;
        int currentColumn = currentIndex % numColumns;

        int newRow = (currentRow + rowOffset + numRows) % numRows;
        int newColumn = (currentColumn + columnOffset + numColumns) % numColumns;

        int newIndex = newRow * numColumns + newColumn;

        if (newIndex >= 0 && newIndex < weapons.Count)
        {
            currentShopItem = weapons[newIndex].transform;
            
            Transform cameraTransform = currentShopItem.GetComponent<ItemObject>().camPos;
            //dialogueCamera.transform.position = cameraTransform.position;
            dialogueCamera.transform.rotation = cameraTransform.rotation;
            virtualCamera.LookAt = currentShopItem.GetComponent<ItemObject>().camTarg;

            Vector3 targetPosition = cameraTransform.position;
            AudioManager.instance.PlaySFX(7, null);
            StartCoroutine(TranslateCamera(targetPosition));
        }

    }

    private IEnumerator TranslateCamera(Vector3 targetPosition)
    {
        float elapsedTime = 0f;
        float duration = 0.5f; // The duration of the camera translation

        Vector3 startPosition = dialogueCamera.transform.position;
        
        Debug.Log("Trying to move the camera");
        while (elapsedTime < duration)
        {
            cameraTranslating = true;
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);

            // Smoothly translate the camera towards the target position
            dialogueCamera.transform.position = Vector3.Lerp(startPosition, targetPosition, t);
           // dialogueCamera.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
            // Rotate the camera towards the current shop item
            
            yield return null;
        }
        cameraTranslating = false;
    }

    public void ReturnToShopKeeper()
    {
        dialogueCamera.GetComponent<CinemachineVirtualCamera>().LookAt = null;
        dialogueCamera.transform.position = startingCamPosition.position;
        dialogueCamera.transform.rotation = startingCamPosition.rotation;
        currentDialogue = currentNPC.dialogues[0];
        LoadNextDialogue(0);
        shopItemInfo.SetActive(false);
    }
}
