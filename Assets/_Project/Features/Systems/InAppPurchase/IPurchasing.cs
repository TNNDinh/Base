using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPurchasing
{
    Action<bool> OnTransactionRestored { get; set; }
    
    Action<string> OnPurchaseFailed { get; set; }
    
    /// <summary>
    /// Gọi trước khi call action callback purchase
    /// </summary>
    Action<string> OnPurchaseCompleteBeforeCallback { get; set; }
    
    /// <summary>
    /// Gọi sau khi call action callback purchase
    /// </summary>
    Action<string> OnPurchaseComplete { get; set; }
    
    List<string> GetConsumableProducts();
    
    List<string> GetNonConsumableProducts();

    void RestoreItem();
}
