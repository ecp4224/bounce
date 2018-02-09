using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;

// Deriving the Purchaser class from IStoreListener enables it to receive messages from Unity Purchasing.
public class Purchaser : MonoBehaviour, IStoreListener
{
	public int[] CoinAmounts = new int[0];

	private static IStoreController m_StoreController;          // The Unity Purchasing system.
	private static IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.

	// Product identifiers for all products capable of being purchased: 
	// "convenience" general identifiers for use with Purchasing, and their store-specific identifier 
	// counterparts for use with and outside of Unity Purchasing. Define store-specific identifiers 
	// also on each platform's publisher dashboard (iTunes Connect, Google Play Developer Console, etc.)

	// General product identifiers for the consumable, non-consumable, and subscription products.
	// Use these handles in the code to reference which product to purchase. Also use these values 
	// when defining the Product Identifiers on the store. Except, for illustration purposes, the 
	// kProductIDSubscription - it has custom Apple and Google identifiers. We declare their store-
	// specific mapping to Unity Purchasing's AddProduct, below.
	public static string kBuyCoins = "com.kpegames18.bouncy.quickbounce_buy_coins_";
	public static string kRemoveAds = "com.kpegames18.bouncy.quickbounce_remove_ads";

	//Keep a hashmap of all functions that are awaiting a purchase result for a certain product
	//The key is the ID of the product (either kRemoveAd or kBuyCoins)
	//The value is the actual function to invoke and get a result from
	private Dictionary<string, Func<Product, PurchaseProcessingResult>> asyncSuccessCache = new Dictionary<string, Func<Product, PurchaseProcessingResult>> ();
	private Dictionary<string, Action<Product>> asyncFailCache = new Dictionary<string, Action<Product>> ();

	void Start()
	{
		// If we haven't set up the Unity Purchasing reference
		if (m_StoreController == null)
		{
			// Begin to configure our connection to Purchasing
			InitializePurchasing();
		}
	}

	public void InitializePurchasing() 
	{
		// If we have already connected to Purchasing ...
		if (IsInitialized)
		{
			// ... we are done here.
			return;
		}

		// Create a builder, first passing in a suite of Unity provided stores.
		var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

		foreach (int coinAmount in CoinAmounts) {
			builder.AddProduct (kBuyCoins + coinAmount, ProductType.Consumable);
		}

		builder.AddProduct (kRemoveAds, ProductType.NonConsumable);

		// Kick off the remainder of the set-up with an asynchrounous call, passing the configuration 
		// and this class' instance. Expect a response either in OnInitialized or OnInitializeFailed.
		UnityPurchasing.Initialize(this, builder);
	}


	public bool IsInitialized
	{
		get {
			// Only say we are initialized if both the Purchasing references are set.
			return m_StoreController != null && m_StoreExtensionProvider != null;
		}
	}

	public void BuyRemoveAds(Func<Product, PurchaseProcessingResult> onPurchase = null, Action<Product> onFail = null)
	{
		BuyProductID (kRemoveAds, onPurchase, onFail);
	}
		
	public void BuyCoins(int amount, Func<Product, PurchaseProcessingResult> onPurchase = null, Action<Product> onFail = null) 
	{
		if (!CoinAmounts.Contains (amount)) {
			throw new ArgumentException ("Coin purchase amount not set in unity editor!");
		}

		var productID = kBuyCoins + amount;

		BuyProductID (productID, onPurchase, onFail);
	}

	void BuyProductID(string productId, Func<Product, PurchaseProcessingResult> action = null, Action<Product> onFail = null)
	{
		// If Purchasing has been initialized ...
		if (IsInitialized)
		{
			// ... look up the Product reference with the general product identifier and the Purchasing 
			// system's products collection.
			Product product = m_StoreController.products.WithID(productId);

			// If the look up found a product for this device's store and that product is ready to be sold ... 
			if (product != null && product.availableToPurchase)
			{
				if (action != null) {
					if (asyncSuccessCache.ContainsKey (productId)) {
						asyncSuccessCache.Remove (productId);
					}

					asyncSuccessCache.Add (productId, action);
				}

				if (onFail != null) {
					if (asyncFailCache.ContainsKey (productId)) {
						asyncFailCache.Remove (productId);
					}

					asyncFailCache.Add (productId, onFail);
				}

				Debug.Log(string.Format("Purchasing product asychronously: '{0}'", product.definition.id));
				// ... buy the product. Expect a response either through ProcessPurchase or OnPurchaseFailed 
				// asynchronously.
				m_StoreController.InitiatePurchase(product);
			}
			// Otherwise ...
			else
			{
				// ... report the product look-up failure situation  
				Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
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


	// Restore purchases previously made by this customer. Some platforms automatically restore purchases, like Google. 
	// Apple currently requires explicit purchase restoration for IAP, conditionally displaying a password prompt.
	public void RestorePurchases()
	{
		// If Purchasing has not yet been set up ...
		if (!IsInitialized)
		{
			// ... report the situation and stop restoring. Consider either waiting longer, or retrying initialization.
			Debug.Log("RestorePurchases FAIL. Not initialized.");
			return;
		}

		// If we are running on an Apple device ... 
		if (Application.platform == RuntimePlatform.IPhonePlayer || 
			Application.platform == RuntimePlatform.OSXPlayer)
		{
			// ... begin restoring purchases
			Debug.Log("RestorePurchases started ...");

			// Fetch the Apple store-specific subsystem.
			var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
			// Begin the asynchronous process of restoring purchases. Expect a confirmation response in 
			// the Action<bool> below, and ProcessPurchase if there are previously purchased products to restore.
			apple.RestoreTransactions((result) => {
				// The first phase of restoration. If no more responses are received on ProcessPurchase then 
				// no purchases are available to be restored.
				Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
			});
		}
		// Otherwise ...
		else
		{
			// We are not running on an Apple device. No work is necessary to restore purchases.
			Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
		}
	}


	//  
	// --- IStoreListener
	//

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		// Purchasing has succeeded initializing. Collect our Purchasing references.
		Debug.Log("OnInitialized: PASS");

		// Overall Purchasing system, configured with products for this application.
		m_StoreController = controller;
		// Store specific subsystem, for accessing device-specific store features.
		m_StoreExtensionProvider = extensions;
	}


	public void OnInitializeFailed(InitializationFailureReason error)
	{
		// Purchasing set-up has not succeeded. Check error for reason. Consider sharing this reason with the user.
		Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
	}


	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args) 
	{
		Product product = args.purchasedProduct;
		if (asyncSuccessCache.ContainsKey (product.definition.id)) {
			Func<Product, PurchaseProcessingResult> action = asyncSuccessCache [product.definition.id];
			asyncSuccessCache.Remove (product.definition.id);
			return action (product);
		}

		if (asyncFailCache.ContainsKey (product.definition.id)) {
			//Do nothing and remove it
			asyncFailCache.Remove(product.definition.id);
		}

		Debug.LogWarning ("A purchase was made but nothing handled the transaction!!! (Product: " + product.definition.id + ")");
		return PurchaseProcessingResult.Complete;
	}


	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
	{
		if (asyncFailCache.ContainsKey (product.definition.id)) {
			Action<Product> action = asyncFailCache [product.definition.id];
			asyncFailCache.Remove (product.definition.id);
			action (product);
		}

		if (asyncSuccessCache.ContainsKey (product.definition.id)) {
			//Do nothing and remove it
			asyncSuccessCache.Remove(product.definition.id);
		}

		//asyncCache.Remove (product.definition.id);
		// A product purchase attempt did not succeed. Check failureReason for more detail. Consider sharing 
		// this reason with the user to guide their troubleshooting actions.
		Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));
	}
}
