// 스팀판: Unity IAP를 빼면서 남은 코드가 쓰던 형만 남겼다.
// ProductType은 iap_product_infos.csv의 productType 열(이름)으로 읽는다.
public enum ProductType
{
    Consumable = 0,
    NonConsumable = 1,
    Subscription = 2,
}

public class ProductDefinition
{
    public readonly string id;
    public ProductDefinition(string id) { this.id = id; }
}

public class ProductMetadata
{
    public decimal localizedPrice;
    public string isoCurrencyCode = "KRW";
}

public class Product
{
    public readonly ProductDefinition definition;
    public readonly ProductMetadata metadata = new ProductMetadata();
    public Product(string id) { definition = new ProductDefinition(id); }
}

public class PurchaseEventArgs
{
    public Product purchasedProduct;
}
