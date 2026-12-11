namespace Domain;

public class PurchaseRecord : IBaseEntity
{
    public Guid Id { get; set; } = Guid.Empty;
    public DateTime PurchaseTime { get; set; }
    public Reward? PurchasedReward { get; set; }

    // For EF core
    public PurchaseRecord()
    {
    }

    public PurchaseRecord(DateTime purchaseTime, Reward purchasedReward)
    {
        PurchaseTime = purchaseTime;
        PurchasedReward = purchasedReward;
    }
}
