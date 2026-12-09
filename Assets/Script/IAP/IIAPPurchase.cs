public interface IIAPPurchase
{
    void SetProductID(string packageID);
    string GetProductID();
    void OnPurchase();
    string GetName();
    double GetPriceInDollar();
}
