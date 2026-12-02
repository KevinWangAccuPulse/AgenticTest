using System.IO;

namespace AgenticTestApp.Tests;

[TestClass]
public sealed class RequirementStoreTests
{
    private string _directory = null!;
    private string _filePath = null!;

    [TestInitialize]
    public void Setup()
    {
        _directory = Path.Combine(Path.GetTempPath(), "AgenticTestApp.Tests", Guid.NewGuid().ToString("N"));
        _filePath = Path.Combine(_directory, "nested", "requirements.json");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [TestMethod]
    public void Load_FileMissing_ReturnsEmpty()
    {
        var store = new RequirementStore(_filePath);

        Assert.IsEmpty(store.Load());
    }

    [TestMethod]
    public void Add_CreatesDirectoryAndFile_AndTrimsInput()
    {
        var store = new RequirementStore(_filePath);

        var requirement = store.Add("  登录功能  ", "  支持用户名密码  ");

        Assert.IsTrue(File.Exists(_filePath));
        Assert.AreEqual(1, requirement.Id);
        Assert.AreEqual("登录功能", requirement.Title);
        Assert.AreEqual("支持用户名密码", requirement.Description);
    }

    [TestMethod]
    public void Add_MultipleTimes_AppendsWithIncrementingIds_AndPersists()
    {
        var store = new RequirementStore(_filePath);

        store.Add("A", "a");
        store.Add("B", null);

        var loaded = new RequirementStore(_filePath).Load();
        Assert.HasCount(2, loaded);
        Assert.AreEqual(1, loaded[0].Id);
        Assert.AreEqual("A", loaded[0].Title);
        Assert.AreEqual(2, loaded[1].Id);
        Assert.AreEqual(string.Empty, loaded[1].Description);
    }

    [TestMethod]
    public void Add_DoesNotLeaveTempFile()
    {
        var store = new RequirementStore(_filePath);

        store.Add("A", "a");

        Assert.IsFalse(File.Exists(_filePath + ".tmp"));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void Add_BlankTitle_Throws(string? title)
    {
        var store = new RequirementStore(_filePath);

        Assert.Throws<ArgumentException>(() => store.Add(title!, "desc"));
        Assert.IsFalse(File.Exists(_filePath));
    }

    [TestMethod]
    public void Constructor_BlankPath_Throws()
    {
        Assert.Throws<ArgumentException>(() => new RequirementStore(" "));
    }

    [TestMethod]
    public void Load_EmptyFile_ReturnsEmpty()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, "  ");

        Assert.IsEmpty(new RequirementStore(_filePath).Load());
    }
}
