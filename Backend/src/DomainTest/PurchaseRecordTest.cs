using Domain;

namespace DomainTest;

[TestClass]
public class PurchaseRecordTest
{
    [TestMethod]
    public void PurchaseRecord_Create()
    {
        var purchaseTime = DateTime.Now;
        var reward = new Reward("reward", "desc", 10u, 5);
        var purchaseRecord = new PurchaseRecord(purchaseTime, reward);
        purchaseRecord.Id = Guid.Empty;
        Assert.AreEqual(purchaseRecord.Id, Guid.Empty);
        Assert.AreEqual(purchaseRecord.PurchaseTime, purchaseTime);
        Assert.AreEqual(purchaseRecord.PurchasedReward, reward);
    }
}
