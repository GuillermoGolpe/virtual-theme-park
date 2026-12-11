using Domain;

namespace DomainTest;

[TestClass]
public class SystemConfigurationTest
{
    [TestMethod]
    public void IdGetTester()
    {
        var config = new SystemConfiguration
        {
            Id = Guid.NewGuid(),
            Key = "TestKey",
            Value = "TestValue"
        };

        Assert.AreNotEqual(Guid.Empty, config.Id);
    }

    [TestMethod]
    public void KeyGetTester()
    {
        var config = new SystemConfiguration
        {
            Id = Guid.NewGuid(),
            Key = "TestKey",
            Value = "TestValue"
        };

        Assert.AreEqual("TestKey", config.Key);
    }
}
