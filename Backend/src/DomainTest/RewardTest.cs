using Domain;

namespace DomainTest;

[TestClass]
public class RewardTest
{
    [TestMethod]
    public void BasicConstructor()
    {
        var name = "reward";
        var description = "desc";
        var price = 10u;
        var stock = 5u;
        var reward = new Reward(name, description, price, stock);

        Assert.AreEqual(reward.Id, Guid.Empty);
        Assert.AreEqual(reward.Name, name);
        Assert.AreEqual(reward.Description, description);
        Assert.AreEqual(reward.Price, price);
        Assert.AreEqual(reward.Stock, stock);
        Assert.IsNull(reward.RequiredLevel);
    }

    [TestMethod]
    public void ConstructorForRewardWithRequiredLevel()
    {
        var name = "reward";
        var description = "desc";
        var price = 10u;
        var stock = 5u;
        MembershipLevel requiredLevel = MembershipLevel.Premium;
        var reward = new Reward(name, description, price, stock, requiredLevel);

        Assert.AreEqual(reward.RequiredLevel, requiredLevel);
    }
}
