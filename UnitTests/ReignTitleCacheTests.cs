using System.Text.Json;

namespace Violty.Globalization.Tests;

[TestClass]
public sealed class ReignTitleCacheTests
{
    private enum TestTitle { Supported = 1, Unsupported = 2 }

    private sealed class ConcurrentChineseDynasty(CountdownEvent entered, ManualResetEventSlim release)
        : BaseChineseDynastyInfo<TestTitle>("测试", "Test", "测试", 1, 2, [])
    {
        protected override ReignTitleInfo<TestTitle>? CreateReignTitle(TestTitle key)
        {
            if (key != TestTitle.Supported) return null;
            entered.Signal();
            if (!release.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException("Timed out waiting to release concurrent creators.");
            return new(key, "年号", 1, 2);
        }
    }

    private sealed class VietnameseDynasty()
        : BaseVietnameseDynastyInfo<TestTitle>("Test", "测试", "Test", "测试", 1, 2, [])
    {
        protected override ReignTitleInfo<TestTitle>? CreateReignTitle(TestTitle key)
            => key == TestTitle.Supported ? new(key, "年号", 1, 2) : null;

        public override IReadOnlyList<TestTitle> GetReignTitles() => [TestTitle.Supported];
    }

    private sealed class TitleFactory : BaseReignTitleInfoFactory<TestTitle>
    {
        protected override ReignTitleInfo<TestTitle>? CreateReignTitle(TestTitle key)
            => key == TestTitle.Supported ? new(key, "年号", 1, 2) : null;

        public override IReadOnlyList<TestTitle> GetReignTitles() => [TestTitle.Supported];
    }

    [TestMethod]
    public async Task ConcurrentGetAndTryGetReturnTheSameCachedInstance()
    {
        using var entered = new CountdownEvent(2);
        using var release = new ManualResetEventSlim();
        var dynasty = new ConcurrentChineseDynasty(entered, release);
        var get = Task.Factory.StartNew(() => dynasty.GetReignTitle(TestTitle.Supported), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        var tryGet = Task.Factory.StartNew(() =>
        {
            Assert.IsTrue(dynasty.TryGetReignTitle(TestTitle.Supported, out var info));
            return info;
        }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);

        bool bothEntered;
        try
        {
            bothEntered = entered.Wait(TimeSpan.FromSeconds(10));
        }
        finally
        {
            release.Set();
        }

        var results = await Task.WhenAll(get, tryGet);
        Assert.IsTrue(bothEntered, "Both concurrent lookups should be able to create a candidate.");
        Assert.AreSame(results[0], results[1]);
        Assert.AreSame(results[0], dynasty.GetReignTitle(TestTitle.Supported));
        Assert.IsFalse(dynasty.TryGetReignTitle(TestTitle.Unsupported, out var missing));
        Assert.IsNull(missing);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => dynasty.GetReignTitle(TestTitle.Unsupported));
        using var json = JsonDocument.Parse(dynasty.ToJson().ToString());
        var titles = json.RootElement.GetProperty("reignTitles");
        Assert.AreEqual(1, titles.GetArrayLength());
        Assert.AreEqual("年号", titles[0].GetProperty("title").GetString());
    }

    [TestMethod]
    public void VietnameseAndGenericFactoriesPreserveLookupAndJsonBehavior()
    {
        var dynasty = new VietnameseDynasty();
        var info = dynasty.GetReignTitle(TestTitle.Supported);
        Assert.IsTrue(dynasty.TryGetReignTitle(TestTitle.Supported, out var cached));
        Assert.AreSame(info, cached);
        Assert.AreSame(info, dynasty.GetReignTitle("年号"));
        Assert.IsFalse(dynasty.TryGetReignTitle(TestTitle.Unsupported, out var missing));
        Assert.IsNull(missing);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => dynasty.GetReignTitle(TestTitle.Unsupported));
        using var json = JsonDocument.Parse(dynasty.ToJson().ToString());
        Assert.AreEqual("年号", json.RootElement.GetProperty("reignTitles")[0].GetProperty("title").GetString());

        var factory = new TitleFactory();
        var title = factory.GetReignTitle(TestTitle.Supported);
        Assert.AreSame(title, factory.GetReignTitle("年号"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => factory.GetReignTitle(TestTitle.Unsupported));
    }
}
