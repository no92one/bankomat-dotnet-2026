using System.Reflection;
using ATM;
namespace app.Tests;

public class AtmTest
{
    private AtmService atm = new AtmService(11000);
    private Card card = new Card("1234-5678", "0123", new Account(9000));

    [Fact]
    public void checkCardIsInserted()
    {
        Assert.False(atm.HasCardInserted);

        atm.InsertCard(card);

        Assert.True(atm.HasCardInserted);
    }

    [Fact]
    public void WrongPinTestATM()
    {
        atm.InsertCard(card);

        Assert.False(atm.EnterPin("1234"));
    }

    [Fact]
    public void CorrectPinTestATM()
    {
        atm.InsertCard(card);

        Assert.True(atm.EnterPin("0123"));
    }

    [Fact]
    public void withdrawFromATM()
    {
        atm.InsertCard(card);
        atm.EnterPin("0123");

        atm.Withdraw(5000);

        Assert.Equal(4000, atm.GetBalance());
    }

    [Fact]
    public void EjectCard()
    {
        atm.InsertCard(card);
        atm.EjectCard();

        Assert.False(atm.HasCardInserted);
    }

    [Fact]
    public void withdrawToMuchFromATM()
    {
        atm.InsertCard(card);
        atm.EnterPin("0123");

        atm.Withdraw(5000);

        atm.Withdraw(7000);

        Assert.Equal(4000, atm.GetBalance());
    }

    [Fact]
    public void withdrawToMuchFromCard()
    {
        atm.InsertCard(card);
        atm.EnterPin("0123");

        atm.Withdraw(5000);

        atm.Withdraw(6000);

        Assert.Equal(4000, atm.GetBalance());
    }

}


