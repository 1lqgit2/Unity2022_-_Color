using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using System;
using DG.Tweening;

public class UIShop : UIPanel
{
    public ShopItem[] shopItems;
    public Button[] btnIAPPurchase;
    public Button btnClose;

    private void Start()
    {
        btnClose.onClick.AddListener(Hide);
        for (int i = 0; i < btnIAPPurchase.Length; i++)
        {
            int index = i; // Create a local copy of i
            btnIAPPurchase[i].onClick.AddListener(() => BuyIAPPackage(shopItems[index]));
        }
    }

    private void Restore()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
    }


    private string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60);
        int secs = Mathf.FloorToInt(seconds % 60);
        return $"{minutes:D2}:{secs:D2}";
    }

    public override void Show()
    {
        base.Show();
        if (GameManager.Instance.currentState == GameState.Playing)
            GameManager.Instance.currentState = GameState.InPause;
    }

    public override void Hide()
    {
        SoundManager.Instance.PlaySFX(SoundManager.Instance.clickSfx);
        base.Hide();
        if (GameManager.Instance.currentState == GameState.InPause)
            GameManager.Instance.currentState = GameState.Playing;
        GameManager.Instance.uiManager.uiCoinDisplay.Hide();
        GameManager.Instance.uiManager.uiHeartDisplay.Hide();
    }

    public void BuyIAPPackage(ShopItem shopItem)
    {
        Debug.Log("BUY IAP PACKAGE : " + shopItem.itemId);
        IAPManager.instance.BuyConsumable(shopItem.itemId, (string iapID, IAPManager.IAP_CALLBACK_STATE state) =>
        {
            if (state == IAPManager.IAP_CALLBACK_STATE.SUCCESS)
            {

                BuySuccesss(shopItem);
            }
            else
            {
                Debug.Log("Buy Fail!");

            }
        });



    }

    public void BuySuccesss(ShopItem shopItem)
    {
        switch (shopItem.itemType)
        {
            case ShopItem.ShopItemType.RemoveAdsPack:
                if (shopItem.itemId == Config.IAPPackageID.NoAdsPack)
                {
                    GameManager.Instance.AddCoins(shopItem.coinAmount);
                    AdsControl.Instance.RemoveAds();
                }
                else
                {
                    AdsControl.Instance.RemoveAds();
                }
                break;
            case ShopItem.ShopItemType.BundlePack:
                GameManager.Instance.AddCoins(shopItem.coinAmount);
                HeartManager.Instance.ActivateInfiniteHeart(shopItem.heartInfinitiveTimer);
                PropManager.Instance.AddPropUses(PropType.Freezing, shopItem.freezingPropAmount);
                PropManager.Instance.AddPropUses(PropType.Hammer, shopItem.hammerPropAmoutn);
                PropManager.Instance.AddPropUses(PropType.Magic, shopItem.magicPropAmount);
                break;
            case ShopItem.ShopItemType.CoinPack:
                GameManager.Instance.AddCoins(shopItem.coinAmount);
                break;
        }
    }
}

[System.Serializable]
public class ShopItem
{
    public enum ShopItemType
    {
        RemoveAdsPack,
        BundlePack,
        CoinPack
    }
    public Config.IAPPackageID itemId;
    public ShopItemType itemType;
    public string itemName;
    public Sprite icon;
    public int coinAmount;
    public int heartInfinitiveTimer;
    public int freezingPropAmount;
    public int hammerPropAmoutn;
    public int magicPropAmount;

}