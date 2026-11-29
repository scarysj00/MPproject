using NUnit.Framework;

public class PlatformServiceTests
{
    [Test]
    public void SaveAndLoad_RoundTrip()
    {
        IPlatformService svc = new EditorPlatformService();
        svc.SaveString("test_key", "hello");
        Assert.AreEqual("hello", svc.LoadString("test_key", ""));
    }

    [Test]
    public void Load_ReturnsDefault_WhenMissing()
    {
        IPlatformService svc = new EditorPlatformService();
        Assert.AreEqual("none", svc.LoadString("no_such_key_xyz", "none"));
    }
}