#if (UNITY_ANDROID || UNITY_IPHONE || UNITY_IOS) && !UNITY_EDITOR
#define RECEIPT_VALIDATION
#endif

using Assets.Scripts._2.BUS.Systems;
//using AppsFlyerSDK;
using Assets.Scripts._4.CORE.Frameworks;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Security;
using AppsFlyerSDK;
using MergeTwo;
using MergeTwo._Project.Core.Localize.Localization;
using TigerForge;
using UnityEngine.Purchasing.Extension;

#if RECEIPT_VALIDATION
using UnityEngine.Purchasing.Security;
#endif

public class InAppManager : Singleton<InAppManager>, IDetailedStoreListener// IStoreListener
{
    public List<string> nonConsume = new List<string>();

    private static IStoreController m_StoreController; // The Unity Purchasing system.
    private static IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.
    private IAppleExtensions m_AppleExtensions;
    private IGooglePlayStoreExtensions m_GooglePlayStoreExtensions;
    private ITransactionHistoryExtensions m_TransactionHistoryExtensions;

    private Action callbackPay;

    private string productId;

    private bool m_PurchaseInProgress;
    private bool m_IsGooglePlayStoreSelected;
    private bool m_IsAppleStoreSelected;
    private bool isTestIAP = false;

    private readonly IPurchasing _purchasing = new InAppPurchase();
    private const string k_Environment = "production";

    void Awake()
    {
        Init();

        void OnSucces()
        {
            Debug.Log("---------INIT unity service success--------");
        }
        void OnFail(string e)
        {
            Debug.LogError("---------INIT unity service fail-------\n" + e);
        }
        Initialize(OnSucces, OnFail);
    }

    private void Initialize(Action onSuccess, Action<string> onError)
    {
        try
        {
            var options = new InitializationOptions().SetEnvironmentName(k_Environment);

            UnityServices.InitializeAsync(options).ContinueWith(task => onSuccess());
        }
        catch (Exception exception)
        {
            onError(exception.Message);
        }
    }

    private static string GetAppsflyerRevenue(decimal amount)
    {
        decimal val = amount;
        //DataPlayer.GetModule<PlayerShop>().SetPaying(val);
        return val.ToString("F20");
    }

    public void SetIsTestIAP(bool isTest)
    {
        isTestIAP = isTest;
    }

    #region InitData

    private void AddConsumableIds(ConfigurationBuilder builder)
    {
        void OnAddConsumableIds(string packNameId, ProductType type = ProductType.Consumable)
        {
            builder.AddProduct(packNameId, type);
            if (type == ProductType.NonConsumable)
            {
                nonConsume.Add(packNameId);
            }
        }

        var productIds = _purchasing.GetConsumableProducts();
        foreach (var product in productIds)
        {
            OnAddConsumableIds(product, ProductType.Consumable);
        }

        var nonConsumeProductIds = _purchasing.GetNonConsumableProducts();
        foreach (var product in nonConsumeProductIds)
        {
            OnAddConsumableIds(product, ProductType.NonConsumable);
        }
    }

    public void Init()
    {
        var module = StandardPurchasingModule.Instance();
        m_IsGooglePlayStoreSelected =
            Application.platform == RuntimePlatform.Android && module.appStore == AppStore.GooglePlay;
        m_IsAppleStoreSelected = Application.platform == RuntimePlatform.IPhonePlayer &&
                                 module.appStore == AppStore.AppleAppStore;
        // If we have already connected to Purchasing ...
        if (IsInitialized())
        {
            return;
        }


        // If we haven't set up the Unity Purchasing reference
        if (m_StoreController == null)
        {
            // Begin to configure our connection to Purchasing
            try
            {
                // Create a builder, first passing in a suite of Unity provided stores.
                var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

                AddConsumableIds(builder);

                // Kick off the remainder of the set-up with an asynchrounous call, passing the configuration 
                // and this class' instance. Expect a response either in OnInitialized or OnInitializeFailed.
                Debug.Log("[IAP] Initialize IAP");
                UnityPurchasing.Initialize(this, builder);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
        else
        {
        }

        //InvokeCallbackInitIAP(false);
    }

    public bool IsInitialized()
    {
        //#if UNITY_IAP
        // Only say we are initialized if both the Purchasing references are set.
        return m_StoreController != null && m_StoreExtensionProvider != null;
        //#else
        //            return false;
        //#endif
    }

    #endregion

    #region Payment actions

    private void TrackingFirebase(string source = "", string sourceId = "", string productId = "")
    {
        FirebaseEvent.purchase_click.Send(new FirebaseEventConfig()
        {
            source = source,
            source_detail = sourceId,
            product_id = productId,
        });
    }

    private void TrackingAppsflyer(Product pro)
    {
        AppFlyerEvent.af_purchase.Send(new AppflyerEventConfig()
        {
            player_id = null,
            af_content_id = pro.definition.id,
            //af_revenue = decimal.Multiply(pro.metadata.localizedPrice, 1m).ToString()
            af_revenue = pro.metadata.localizedPrice.ToString("F20")
        });
    }

    public static void AppsFlyerPurchaseEvent(Product product)
    { 
        var value = GetAppsflyerRevenue(product.metadata.localizedPrice);
        AppFlyerEvent.af_purchase.Send(new AppflyerEventConfig()
        {
            player_id = SystemInfo.deviceUniqueIdentifier,
            af_revenue = value,
            //iap_revenue_usd = value,
            af_content_id = product.definition.id,
            af_currency = product.metadata.isoCurrencyCode,
        });

        //TrackingService.SetUserProperty(new UserPropertyConfig()
        //{
        //    iap_revenue_usd = value,
        //});
    }

    public void Buy(string productID, Action callBack, string source = "", string sourceId = "", Action unSuccess = null)
    {
        if (GameSystems.isCheat && isTestIAP)
        {
            productId = productID;
            _purchasing.OnPurchaseCompleteBeforeCallback?.Invoke(productId);
            callBack?.Invoke();
            m_PurchaseInProgress = false;
            _purchasing.OnPurchaseComplete?.Invoke(productId);
            EmitForceSyncData();
            unSuccess?.Invoke();
            return;
        }
        
        
        try
        {
            TrackingFirebase(source, sourceId, productID);
        }
        catch { }


        callBack += () =>
        {
            // if (ProfileManager.IsLogon())
            // {
            //     PlayerDataSyncManager.Instance.PushPlayerData(true, showMessage: false, runInBackground: true).Forget();
            // }
        };


        try
        {
            if (m_PurchaseInProgress == true)
            {
                Debug.Log("Please wait, purchase in progress");
                unSuccess?.Invoke();
                return;
            }

            if (m_StoreController == null)
            {
                Debug.LogError("Purchasing is not initialized");
                unSuccess?.Invoke();
                return;
            }

            if (m_StoreController.products.WithID(productID) == null)
            {
                Debug.LogError("No product has id " + productID);
                unSuccess?.Invoke();
                return;
            }

            m_PurchaseInProgress = true;
            Debug.Log("[IAP] Purchasing product: " + productId);

            callbackPay = callBack;
            productId = productID;

            if (isTestIAP /*|| GameSystems.Cheat.IAP*/)
            {
                _purchasing.OnPurchaseCompleteBeforeCallback?.Invoke(productId);
                callBack?.Invoke();
                m_PurchaseInProgress = false;
                _purchasing.OnPurchaseComplete?.Invoke(productId);
                EmitForceSyncData();
                unSuccess?.Invoke();
                return;
            }

#if UNITY_EDITOR
            _purchasing.OnPurchaseCompleteBeforeCallback?.Invoke(productId);
            callBack?.Invoke();
            m_PurchaseInProgress = false;
            _purchasing.OnPurchaseComplete?.Invoke(productId);
            EmitForceSyncData();
#else
            BuyProductID(productID);
#endif
        }
        catch
            (Exception e)
        {
            Debug.LogError(e);
        }
    }

    void BuyProductID(string productId)
    {
        // If Purchasing has been initialized ...
        if (IsInitialized())
        {
            // ... look up the Product reference with the general product identifier and the Purchasing 
            // system's products collection.
            Product product = m_StoreController.products.WithID(productId);

            // If the look up found a product for this device's store and that product is ready to be sold ... 
            if (product != null && product.availableToPurchase)
            {
                Debug.Log(string.Format("Purchasing product asychronously: '{0}'", product.definition.id));
                // ... buy the product. Expect a response either through ProcessPurchase or OnPurchaseFailed 
                // asynchronously.
                m_StoreController.InitiatePurchase(product);
            }
            // Otherwise ...
            else
            {
                // ... report the product look-up failure situation  
                Debug.Log(
                    "BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
            }
        }
        // Otherwise ...
        else
        {
            // ... report the fact Purchasing has not succeeded initializing yet. Consider waiting longer or 
            // retrying initiailization.
            Debug.Log("BuyProductID FAIL. Not initialized.");
        }
    }

    public void RestorePurchases()
    {
        try
        {
            // If Purchasing has not yet been set up ...
            if (!IsInitialized())
            {
                // ... report the situation and stop restoring. Consider either waiting longer, or retrying initialization.
                Debug.Log("[IAP] RestorePurchases FAIL. Not initialized.");
                return;
            }

            if (m_IsGooglePlayStoreSelected)
            {
                m_GooglePlayStoreExtensions.RestoreTransactions(OnTransactionsRestored);
            }
            else if (m_IsAppleStoreSelected)
            {
                m_AppleExtensions.RestoreTransactions(OnTransactionsRestored);
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    private void OnTransactionsRestored(bool success)
    {
        Debug.Log("Transactions restored." + success);
        if (success)
        {
            _purchasing.RestoreItem();
        }

        _purchasing.OnTransactionRestored?.Invoke(success);
    }

    #endregion

    #region Payment event listener

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        // Purchasing has succeeded initializing. Collect our Purchasing references.
        Debug.Log("[IAP] OnInitialized: PASS");

        // Overall Purchasing system, configured with products for this application.
        m_StoreController = controller;
        // Store specific subsystem, for accessing device-specific store features.
        m_StoreExtensionProvider = extensions;

        m_AppleExtensions = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
        m_TransactionHistoryExtensions = m_StoreExtensionProvider.GetExtension<ITransactionHistoryExtensions>();
        m_GooglePlayStoreExtensions = m_StoreExtensionProvider.GetExtension<IGooglePlayStoreExtensions>();

        LogProductDefinitions();
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
    {
        try
        {
            // A product purchase attempt did not succeed. Check failureReason for more detail. Consider sharing 
            // this reason with the user to guide their troubleshooting actions.
            Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}",
                product.definition.storeSpecificId, failureDescription.message));

            // Detailed debugging information
            Debug.Log("Store specific error code: " +
                      m_TransactionHistoryExtensions.GetLastStoreSpecificPurchaseErrorCode());
            if (m_TransactionHistoryExtensions.GetLastPurchaseFailureDescription() != null)
            {
                Debug.Log("Purchase failure description message: " +
                          m_TransactionHistoryExtensions.GetLastPurchaseFailureDescription().message);
            }

            callbackPay = null;
            _purchasing.OnPurchaseFailed?.Invoke(failureDescription.message);
            m_PurchaseInProgress = false;
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        // Purchasing set-up has not succeeded. Check error for reason. Consider sharing this reason with the user.
        Debug.Log("[IAP] Billing failed to initialize!");
        switch (error)
        {
            case InitializationFailureReason.AppNotKnown:
                Debug.LogError("[Buy] Is your App correctly uploaded on the relevant publisher console?");
                break;

            case InitializationFailureReason.PurchasingUnavailable:
                // Ask the user if billing is disabled in device settings.
                Debug.Log("[Buy] Billing disabled!");
                break;

            case InitializationFailureReason.NoProductsAvailable:
                // Developer configuration error; check product metadata.
                Debug.Log("[Buy] No products available for purchase!");
                break;
        }
    }

    public void OnInitializeFailed(InitializationFailureReason error, string? message)
    {
        // Purchasing set-up has not succeeded. Check error for reason. Consider sharing this reason with the user.
        Debug.Log("[IAP] Billing failed to initialize!");
        switch (error)
        {
            case InitializationFailureReason.AppNotKnown:
                Debug.LogError("[Buy] Is your App correctly uploaded on the relevant publisher console?");
                break;

            case InitializationFailureReason.PurchasingUnavailable:
                // Ask the user if billing is disabled in device settings.
                Debug.Log("[Buy] Billing disabled!");
                break;

            case InitializationFailureReason.NoProductsAvailable:
                // Developer configuration error; check product metadata.
                Debug.Log("[Buy] No products available for purchase!");
                break;
        }
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        bool validPurchase = true; // Presume valid for platforms with no R.V.
        m_PurchaseInProgress = false;

        // Unity IAP's validation logic is only included on these platforms.
        var validator = new CrossPlatformValidator(GooglePlayTangle.Data(),
            AppleTangle.Data(), Application.identifier);

#if UNITY_ANDROID || UNITY_IOS || UNITY_STANDALONE_OSX
        // Prepare the validator with the secrets we prepared in the Editor
        // obfuscation window.

        try
        {
            // On Google Play, result has a single product ID.
            // On Apple stores, receipts contain multiple products.
            var result = validator.Validate(args.purchasedProduct.receipt);
            // For informational purposes, we list the receipt(s)
            // Debug.Log("Receipt is valid. Contents:");
            //DataAnalyticsManager.BuyIAP(args.purchasedProduct.receipt, result);
            foreach (IPurchaseReceipt productReceipt in result)
            {
                Debug.Log(productReceipt.productID);
                Debug.Log(productReceipt.purchaseDate);
                Debug.Log(productReceipt.transactionID);
                if (productReceipt is GooglePlayReceipt google)
                {
                    switch (google.purchaseState)
                    {
                        case GooglePurchaseState.Cancelled:
                            Debug.Log("Canceled");
                            validPurchase = false;
                            break;
                        case GooglePurchaseState.Refunded:
                            Debug.Log("Refunded");
                            validPurchase = false;
                            break;
                    }

                    if (google.purchaseState == GooglePurchaseState.Deferred)
                    {
                        Debug.Log("Pending");
                        return PurchaseProcessingResult.Pending;
                    }
                }
            }
        }
        catch (IAPSecurityException)
        {
            Debug.Log("Invalid receipt, not unlocking content");
            validPurchase = false;
        }
#endif

        try
        {
            var result = validator.Validate(args.purchasedProduct.receipt);

            if (validPurchase && result.Any(x => !string.IsNullOrEmpty(x.transactionID)))
            {
                // Unlock the appropriate content here.
                var product = args.purchasedProduct;

                BuyCompleted(product);

                Debug.Log(string.Format("[IAP] ProcessPurchase: PASS. Product: '{0}'", productId));
                //FruitSurvivalTracking.Instance.appsflyer.Purchase(args.purchasedProduct.transactionID, args.purchasedProduct.definition.storeSpecificId, args.purchasedProduct.metadata.localizedPrice, args.purchasedProduct.metadata.isoCurrencyCode);
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            return PurchaseProcessingResult.Pending;
        }

        // Return a flag indicating whether this product has completely been received, or if the application needs 
        // to be reminded of this purchase at next app launch. Use PurchaseProcessingResult.Pending when still 
        // saving purchased products to the cloud, and when that save is delayed. 
        return PurchaseProcessingResult.Complete;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        try
        {
            // A product purchase attempt did not succeed. Check failureReason for more detail. Consider sharing 
            // this reason with the user to guide their troubleshooting actions.
            Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}",
                product.definition.storeSpecificId, failureReason));

            // Detailed debugging information
            Debug.Log("Store specific error code: " +
                      m_TransactionHistoryExtensions.GetLastStoreSpecificPurchaseErrorCode());
            if (m_TransactionHistoryExtensions.GetLastPurchaseFailureDescription() != null)
            {
                Debug.Log("Purchase failure description message: " +
                          m_TransactionHistoryExtensions.GetLastPurchaseFailureDescription().message);
            }

            callbackPay = null;
            _purchasing.OnPurchaseFailed?.Invoke(failureReason.ToString());
            m_PurchaseInProgress = false;
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    #endregion

    public string GetPricingLocalize(string productID)
    {
        var defaultCost = Localization.Current.Get("common", "coming_soon");
        if (m_StoreController == null) return defaultCost;

        var product = m_StoreController.products;

        if (product != null)
        {
            var productId = product.WithID(productID);
            if (productId != null)
            {
                var metaData = productId.metadata;
                if (metaData != null)
                {
                    Debug.Log(productID + " lay duoc gia : " + metaData.localizedPriceString);
                    return metaData.localizedPriceString;
                }
            }
        }
        Debug.LogError(productID + " khong co trong store controller");
        return defaultCost;
    }

    private CultureInfo cultureInfo;

    public string GetPriceWithSale(string productID, float sale)
    {
        var defaultCost = Localization.Current.Get("common", "coming_soon");
        if (m_StoreController == null) return defaultCost;

        var product = m_StoreController.products;

        if (product != null)
        {
            var productId = product.WithID(productID);
            if (productId != null)
            {
                var metaData = productId.metadata;
                if (metaData != null)
                {
                    if (cultureInfo == null)
                    {
                        cultureInfo = CultureInfo.CurrentCulture;
                    }

                    var val = metaData.localizedPrice * (decimal)sale;
                    string formattedAmount = string.Format(cultureInfo, "{0:C}", val);
                    return formattedAmount;
                }
            }
        }

        return defaultCost;
    }

    internal void FakeProcessPurchase(string productId)
    {
        // Unlock the appropriate content here.            

        // if (callbackPay != null)
        // {
        //     callbackPay(true, productId);
        // }
        // else
        // {
        //     Debug.Log("[IAP] Restore purchase id: " + productId);
        // }

        Debug.Log(string.Format("[IAP] ProcessPurchase: PASS. Product: '{0}'", productId));
        callbackPay = null;
        m_PurchaseInProgress = false;
        // Return a flag indicating whether this product has completely been received, or if the application needs 
        // to be reminded of this purchase at next app launch. Use PurchaseProcessingResult.Pending when still 
        // saving purchased products to the cloud, and when that save is delayed. 
        //return PurchaseProcessingResult.Complete;
    }

    private void LogProductDefinitions()
    {
        var products = m_StoreController.products.all;
        foreach (var product in products)
        {
#if UNITY_5_6_OR_NEWER
            Debug.Log(string.Format("id: {0}\nstore-specific id: {1}\ntype: {2}\nenabled: {3}\n", product.definition.id,
                product.definition.storeSpecificId, product.definition.type.ToString(),
                product.definition.enabled ? "enabled" : "disabled"));
#else
            Debug.Log(string.Format("id: {0}\nstore-specific id: {1}\ntype: {2}\n", product.definition.id,
                product.definition.storeSpecificId, product.definition.type.ToString()));
#endif
        }
    }


    public string GetPriceStringById(string id)
    {
        try
        {
            if (id.Length == 0)
            {
                return "";
            }

            return m_StoreController.products.WithID(id).metadata.localizedPriceString;
            //return isoCurrencyCode + localPrices[id];
        }
        catch (Exception e)
        {
            //Debug.LogError(e.ToString() + ": " + id);
            return "";
        }
    }

    private void BuyCompleted(Product product)
    {
        productId = product.definition.id;

        // Flag to cancel multi progress
        if (m_PurchaseInProgress == true)
        {
            Debug.Log("Please wait, purchase in progress");
            return;
        }

        if (m_StoreController == null)
        {
            Debug.LogError("Purchasing is not initialized");
            return;
        }

        if (m_StoreController.products.WithID(productId) == null)
        {
            Debug.LogError("No product has id " + productId);
            return;
        }

        m_PurchaseInProgress = false;

        _purchasing.OnPurchaseCompleteBeforeCallback?.Invoke(productId);

        callbackPay?.Invoke();

        AppsFlyerPurchaseEvent(product);

        ValidateAndSend(product);

        _purchasing.OnPurchaseComplete?.Invoke(productId);


        EmitForceSyncData();

#if !UNITY_EDITOR
        //ShopService.SuggestLogin();
        //if(ProfileManager.IsLogon())
            //PlayerDataSyncManager.Instance.PushPlayerData(true, showMessage: false, runInBackground: true).Forget();
#endif
    }

    private static void EmitForceSyncData()
    {
        EventManager.EmitEvent(EventName.ForceSyncData);
    }

    private const string PublicKey =
        "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAi1xb/WSx4vzpsm0D9chuiSb2bhXo0P2EwFBzlYPOqmRRl+ctxA1weKZ5EfXdCg3vIEF01JAGHpqikqfCHcHK/wdByunu4gDf7ZgvCJsVg2XIGlzQrzIsDzgVQF0OHd894ELrmhM8DmDWctJYapkBfbhuGdUHLQXZxymfcqHVkLaasTtN/bDz4NBpkYd7jWX5xcsCniAPXyYvrnsnEy7QSCAHaklMi8dVZliaHQ937N4ahIcdqFdnUztc7ZgqFUfsbtOUPuWku01fK0QnBJYWWX0yx3d6QhYw1UdYVnQwXgW8HpE16ID2wUfbO+QB1J8OobG7+MUW8tkgPfESOQ841QIDAQAB";

    private void ValidateAndSend(Product product)
    {
        try
        {
            string price = product.metadata.localizedPrice.ToString(CultureInfo.InvariantCulture);

            string currency = product.metadata.isoCurrencyCode;

            var receipt = (Dictionary<string, object>)AFMiniJSON.Json.Deserialize(product.receipt);
            var receiptPayload =
                (Dictionary<string, object>)AFMiniJSON.Json.Deserialize((string)receipt["Payload"]);

#if UNITY_ANDROID

            var purchaseData = (string)receiptPayload["json"];
            var signature = (string)receiptPayload["signature"];
            AppsFlyer.validateAndSendInAppPurchase(PublicKey,
                signature,
                purchaseData,
                price,
                currency,
                null,
                Listener);
#elif UNITY_IOS
                var productIdentifier = product.definition.id;
                var tranactionId = product.transactionID;

                AppsFlyer.validateAndSendInAppPurchase(productIdentifier, price, currency, tranactionId, 
                    null, Listener);
#endif
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    private AppsFlyerListener _listener;
    public AppsFlyerListener Listener
    {
        get
        {
            if (_listener == null) _listener = transform.GetComponent<AppsFlyerListener>();
            if (_listener == null) _listener = gameObject.AddComponent<AppsFlyerListener>();
            return _listener;
        }
    }
}
