namespace Calculator.Tests;

public class InsecureTests
{
    [Fact]
    public void CheckPassword_ReturnsFalse_WhenNoPasswordConfigured()
    {
        Environment.SetEnvironmentVariable("APP_PASSWORD", null);
        Assert.False(Insecure.CheckPassword("anything"));
    }

    [Fact]
    public void CheckPassword_MatchesConfiguredPassword()
    {
        Environment.SetEnvironmentVariable("APP_PASSWORD", "test-value");
        try
        {
            Assert.True(Insecure.CheckPassword("test-value"));
            Assert.False(Insecure.CheckPassword("wrong"));
        }
        finally
        {
            Environment.SetEnvironmentVariable("APP_PASSWORD", null);
        }
    }

    [Fact]
    public void Hash_Returns32Bytes()
    {
        Assert.Equal(32, Insecure.Hash([1, 2, 3]).Length);
    }

    [Fact]
    public void Token_IsNonNegative()
    {
        Assert.True(Insecure.Token() >= 0);
    }
}
