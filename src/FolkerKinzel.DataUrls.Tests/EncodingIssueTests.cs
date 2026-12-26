namespace FolkerKinzel.DataUrls.Tests;

[TestClass]
public class EncodingIssueTests
{
    [TestMethod]
    public void EncodingIssueTest1()
    {
       const string url = "data:text/plain;charset=no-such-charset;base64,SGVsbG8=";

        Assert.IsTrue(DataUrl.TryParse(url, out DataUrlInfo info));

        Assert.IsTrue(info.TryGetData(out EmbeddedData data));

        Assert.IsNotNull(data.Bytes);
    }

}
