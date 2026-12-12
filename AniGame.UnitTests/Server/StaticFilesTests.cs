
using AniGame.Server;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AniGame.UnitTests.Server;

[TestClass]
public class StaticFilesTests
{
    [TestMethod]
    [DataRow("index.html", "text/html; charset=utf-8")]
    [DataRow("style.css", "text/css; charset=utf-8")]
    [DataRow("script.js", "text/javascript; charset=utf-8")]
    [DataRow("image.png", "image/png")]
    [DataRow("image.jpg", "image/jpeg")]
    [DataRow("image.jpeg", "image/jpeg")]
    [DataRow("image.avif", "image/avif")]
    [DataRow("image.webp", "image/webp")]
    [DataRow("image.svg", "image/svg+xml")]
    [DataRow("image.gif", "image/gif")]
    [DataRow("favicon.ico", "image/x-icon")]
    [DataRow("font.woff", "font/woff")]
    [DataRow("font.woff2", "font/woff2")]
    public void GetContentType_KnownExtension_ReturnsCorrectMimeType(
        string filePath, string expected)
    {
        // Arrange
        string path = filePath;

        // Act
        string result = StaticFiles.GetContentType(path);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void GetContentType_UnknownExtension_ReturnsDefaultMimeType()
    {
        // Arrange
        string filePath = "file.xyz";

        // Act
        string result = StaticFiles.GetContentType(filePath);

        // Assert
        Assert.AreEqual("application/octet-stream", result);
    }

    [TestMethod]
    public void GetContentType_UppercaseExtension_ReturnsCorrectMimeType()
    {
        // Arrange
        string filePath = "image.PNG";

        // Act
        string result = StaticFiles.GetContentType(filePath);

        // Assert
        Assert.AreEqual("image/png", result);
    }

    [TestMethod]
    public void GetContentType_NoExtension_ReturnsDefaultMimeType()
    {
        // Arrange
        string filePath = "unknown";

        // Act
        string result = StaticFiles.GetContentType(filePath);

        // Assert
        Assert.AreEqual("application/octet-stream", result);
    }

    [TestMethod]
    public void GetFilePath_ValidPath_ReturnsFullPath()
    {
        // Arrange
        string rootPath = Path.Combine(Path.GetTempPath(), "wwwroot");
        string path = "/style.css";
        string expected = Path.Combine(rootPath, "style.css");

        // Act
        string? result = StaticFiles.GetFilePath(rootPath, path);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void GetFilePath_NestedPath_ReturnsFullPath()
    {
        // Arrange
        string rootPath = Path.Combine(Path.GetTempPath(), "wwwroot");
        string path = "/images/logo_dark.avif";

        string expected = Path.Combine(
            rootPath, "images", "logo_dark.avif");

        // Act
        string? result = StaticFiles.GetFilePath(rootPath, path);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void GetFilePath_EncodedSpace_ReturnsDecodedPath()
    {
        // Arrange
        string rootPath = Path.Combine(Path.GetTempPath(), "wwwroot");
        string path = "/images/card%201.png";

        string expected = Path.Combine(
            rootPath, "images", "card 1.png");

        // Act
        string? result = StaticFiles.GetFilePath(rootPath, path);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("/")]
    [DataRow("style.css")]
    [DataRow("/style.css/")]
    [DataRow("/images//logo_dark.avif")]
    [DataRow("/images/%00.png")]
    [DataRow("/images/%5Clogo.png")]
    [DataRow("/images/test:abc.png")]
    [DataRow("/images/test.png.")]
    [DataRow("/images/test.png%20")]
    public void GetFilePath_InvalidPath_ReturnsNull(string path)
    {
        // Arrange
        string rootPath = Path.Combine(Path.GetTempPath(), "wwwroot");

        // Act
        string? result = StaticFiles.GetFilePath(rootPath, path);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    [DataRow("/../private.css")]
    [DataRow("/images/../../private.css")]
    [DataRow("/%2e%2e/private.css")]
    [DataRow("/images/%2e%2e/%2e%2e/private.css")]
    public void GetFilePath_PathTraversal_ReturnsNull(string path)
    {
        // Arrange
        string rootPath = Path.Combine(Path.GetTempPath(), "wwwroot");

        // Act
        string? result = StaticFiles.GetFilePath(rootPath, path);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetFilePath_NullPath_ReturnsNull()
    {
        // Arrange
        string rootPath = Path.Combine(Path.GetTempPath(), "wwwroot");
        string? path = null;

        // Act
        string? result = StaticFiles.GetFilePath(rootPath, path);

        // Assert
        Assert.IsNull(result);
    }
}
