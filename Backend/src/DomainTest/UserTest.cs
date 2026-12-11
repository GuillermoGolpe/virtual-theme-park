using Domain;

namespace DomainTest;
[TestClass]
public class UserTest
{
    [TestMethod]
    public void UserCompleteConstructor()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");

        Assert.AreEqual(user.Id, Guid.Empty);
        Assert.AreEqual(user.Nfc, Guid.Empty);
        Assert.AreEqual(user.FirstName, "name");
        Assert.AreEqual(user.LastName, "lastName");
        Assert.AreEqual(user.Email, "email@gmail.com");
    }

    [TestMethod]
    public void CheckPasswordReturnsTrueWhenEqual()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        Assert.IsTrue(user.CheckPassword("password"));
    }

    [TestMethod]
    public void CheckPasswordReturnsFalseWhenNotEqual()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        Assert.IsFalse(user.CheckPassword("incorrect_password"));
    }

    [TestMethod]
    public void DefaultUserIsNotAdmin()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        Assert.IsFalse(user.IsAdmin);
    }

    [TestMethod]
    public void UserCanBeAdmin()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsAdmin = true;
        Assert.IsTrue(user.IsAdmin);
    }

    [TestMethod]
    public void DefaultUserIsNotOperator()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        Assert.IsFalse(user.IsOperator);
    }

    [TestMethod]
    public void UserCanBeOperator()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsOperator = true;
        Assert.IsTrue(user.IsOperator);
    }

    [TestMethod]
    public void DefaultUserIsNotVisitor()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        Assert.IsFalse(user.IsVisitor);
    }

    [TestMethod]
    public void UserCanBeVisitor()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        Assert.IsTrue(user.IsVisitor);
    }

    [TestMethod]
    public void NonVisitorDoesNotHaveVisitorProfile()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        Assert.IsNull(user.VisitorProfile);
    }

    [TestMethod]
    public void VisitorHasVisitorProfile()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        Assert.IsNotNull(user.VisitorProfile);
    }

    [TestMethod]
    public void UnassignedVisitorDoesNotHaveVisitorProfile()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        user.IsVisitor = false;
        Assert.IsNull(user.VisitorProfile);
    }

    [TestMethod]
    public void PreviouslyUnassignedVisitorKeepsTheSameVisitorProfile()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var visitorProfile = user.VisitorProfile;
        user.IsVisitor = false;
        user.IsVisitor = true;
        Assert.AreEqual(visitorProfile, user.VisitorProfile);
    }

    [TestMethod]
    public void VisitorProfileHasBirthDate()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        var visitorBirthDate = new DateTime(2004, 7, 17);
        user.VisitorProfile!.BirthDate = visitorBirthDate;
        Assert.AreEqual(user.VisitorProfile.BirthDate, visitorBirthDate);
    }

    [TestMethod]
    public void VisitorProfileHasDailyPoints()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        user.IsVisitor = true;
        user.VisitorProfile!.DailyPoints = 10;
        Assert.AreEqual(user.VisitorProfile.DailyPoints, 10);
    }

    [TestMethod]
    public void SetNFCSuccessfully()
    {
        var user = new User("name", "lastName", "email@gmail.com", "password");
        var nfc = Guid.NewGuid();
        user.Nfc = nfc;
        Assert.AreEqual(user.Nfc, nfc);
    }
}
