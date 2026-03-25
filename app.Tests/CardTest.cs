using ATM;
namespace app.Tests;

public class CardTest
{
    private Card card = new Card("1234-5678", "1234", new Account(5000));

    [Fact]
    public void CorrectPinTest()
    {
        Assert.True(card.MatchesPin("1234"));
    }

    [Fact]
    public void WrongPinTest()
    {
        Assert.False(card.MatchesPin("5678"));
    }

}