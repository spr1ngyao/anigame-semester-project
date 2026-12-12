using System;
using System.IO;
using AniGame.HtmlTemplating;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AniGame.UnitTests.HtmlTemplating;

[TestClass]
public class HtmlTemplateRendererTests
{
    private readonly HtmlTemplateRenderer _renderer = new();

    // Подстановка переменных

    [TestMethod]
    public void RenderFromString_ReplacesVariables()
    {
        // Arrange
        var model = new { Name = "Gojo", Level = 100 };
        string template = "<h1>${Name}</h1><p>${Level}</p>";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<h1>Gojo</h1><p>100</p>", result);
    }

    [TestMethod]
    public void RenderFromString_ReplacesRepeatedVariable()
    {
        // Arrange
        var model = new { Name = "Gojo" };
        string template = "${Name} - ${Name}";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("Gojo - Gojo", result);
    }

    [TestMethod]
    public void RenderFromString_ReplacesNestedProperties()
    {
        // Arrange
        var model = new
        {
            Card = new
            {
                Character = new { Name = "Itachi" }
            }
        };

        string template = "<h1>${Card.Character.Name}</h1>";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<h1>Itachi</h1>", result);
    }

    [TestMethod]
    public void RenderFromString_NullPropertyReturnsEmptyString()
    {
        // Arrange
        var model = new { Name = (string?)null };
        string template = "<p>${Name}</p>";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<p></p>", result);
    }

    [TestMethod]
    public void RenderFromString_NullNestedObjectReturnsEmptyString()
    {
        // Arrange
        var model = new { Card = (object?)null };
        string template = "<p>${Card.Name}</p>";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<p></p>", result);
    }

    [TestMethod]
    public void RenderFromString_StaticHtmlRemainsUnchanged()
    {
        // Arrange
        string template = "<h1>AniGame</h1>\n<p>Database</p>";

        // Act
        string result = _renderer.RenderFromString(template, new object());

        // Assert
        Assert.AreEqual(template, result);
    }

    [TestMethod]
    public void RenderFromString_EmptyTemplateReturnsEmptyString()
    {
        // Arrange
        string template = "";

        // Act
        string result = _renderer.RenderFromString(template, new object());

        // Assert
        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void RenderFromString_EncodesHtmlCharacters()
    {
        // Arrange
        var model = new { Name = "<script>alert(1)</script>" };
        string template = "<p>${Name}</p>";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(
            "<p>&lt;script&gt;alert(1)&lt;/script&gt;</p>",
            result);
    }

    // Условные конструкции

    [TestMethod]
    [DataRow(true, "<p>Available</p>")]
    [DataRow(false, "<p>Unavailable</p>")]
    public void RenderFromString_RendersIfElse(
        bool isAvailable, string expected)
    {
        // Arrange
        var model = new { IsAvailable = isAvailable };

        string template =
            "$if(IsAvailable)<p>Available</p>" +
            "$else<p>Unavailable</p>$endif";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow(true, "<p>Available</p>")]
    [DataRow(false, "")]
    public void RenderFromString_RendersIfWithoutElse(
        bool isAvailable, string expected)
    {
        // Arrange
        var model = new { IsAvailable = isAvailable };

        string template =
            "$if(IsAvailable)<p>Available</p>$endif";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    [DataRow(true, true, "<p>UR</p>")]
    [DataRow(true, false, "<p>Common</p>")]
    [DataRow(false, true, "<p>Unavailable</p>")]
    public void RenderFromString_RendersNestedConditions(
        bool isAvailable, bool isRare, string expected)
    {
        // Arrange
        var model = new
        {
            IsAvailable = isAvailable,
            IsRare = isRare
        };

        string template =
            "$if(IsAvailable)" +
                "$if(IsRare)<p>UR</p>" +
                "$else<p>Common</p>$endif" +
            "$else<p>Unavailable</p>$endif";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(expected, result);
    }

    // Циклы

    [TestMethod]
    public void RenderFromString_RendersObjectCollection()
    {
        // Arrange
        var model = new
        {
            Cards = new[]
            {
                new { Name = "Gojo" },
                new { Name = "Itachi" },
                new { Name = "Eren" }
            }
        };

        string template =
            "<ul>$foreach(var card in Cards)" +
            "<li>${card.Name}</li>$endfor</ul>";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(
            "<ul><li>Gojo</li><li>Itachi</li><li>Eren</li></ul>",
            result);
    }

    [TestMethod]
    public void RenderFromString_RendersPrimitiveCollection()
    {
        // Arrange
        var model = new { Numbers = new[] { 1, 2, 3 } };

        string template =
            "$foreach(var number in Numbers)" +
            "<p>${number}</p>$endfor";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<p>1</p><p>2</p><p>3</p>", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyCollectionRendersNothing()
    {
        // Arrange
        var model = new { Cards = Array.Empty<string>() };

        string template =
            "<ul>$foreach(var card in Cards)" +
            "<li>${card}</li>$endfor</ul>";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<ul></ul>", result);
    }

    [TestMethod]
    public void RenderFromString_NullCollectionRendersNothing()
    {
        // Arrange
        var model = new { Cards = (string[]?)null };

        string template =
            "<ul>$foreach(var card in Cards)" +
            "<li>${card}</li>$endfor</ul>";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<ul></ul>", result);
    }

    [TestMethod]
    public void RenderFromString_RootModelAccessibleInsideLoop()
    {
        // Arrange
        var model = new
        {
            Title = "AniGame",
            Cards = new[] { "Gojo", "Itachi" }
        };

        string template =
            "$foreach(var card in Cards)" +
            "<p>${Title}: ${card}</p>$endfor";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(
            "<p>AniGame: Gojo</p><p>AniGame: Itachi</p>",
            result);
    }

    // Вложенные конструкции

    [TestMethod]
    public void RenderFromString_RendersConditionInsideLoop()
    {
        // Arrange
        var model = new
        {
            Cards = new[]
            {
                new { Name = "Gojo", IsAvailable = true },
                new { Name = "Itachi", IsAvailable = false },
                new { Name = "Eren", IsAvailable = true }
            }
        };

        string template =
            "$foreach(var card in Cards)" +
                "$if(card.IsAvailable)" +
                    "<p>${card.Name}</p>" +
                "$endif" +
            "$endfor";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<p>Gojo</p><p>Eren</p>", result);
    }

    [TestMethod]
    [DataRow(true, "<p>Gojo</p><p>Itachi</p>")]
    [DataRow(false, "<p>Hidden</p>")]
    public void RenderFromString_RendersLoopInsideCondition(
        bool showCards, string expected)
    {
        // Arrange
        var model = new
        {
            ShowCards = showCards,
            Cards = new[] { "Gojo", "Itachi" }
        };

        string template =
            "$if(ShowCards)" +
                "$foreach(var card in Cards)" +
                    "<p>${card}</p>" +
                "$endfor" +
            "$else<p>Hidden</p>$endif";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void RenderFromString_RendersNestedLoops()
    {
        // Arrange
        var model = new
        {
            Animes = new[]
            {
                new
                {
                    Name = "Naruto",
                    Characters = new[] { "Itachi", "Sasuke" }
                },
                new
                {
                    Name = "Jujutsu Kaisen",
                    Characters = new[] { "Gojo", "Sukuna" }
                }
            }
        };

        string template =
            "$foreach(var anime in Animes)" +
                "<h2>${anime.Name}</h2>" +
                "$foreach(var character in anime.Characters)" +
                    "<p>${character}</p>" +
                "$endfor" +
            "$endfor";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(
            "<h2>Naruto</h2><p>Itachi</p><p>Sasuke</p>" +
            "<h2>Jujutsu Kaisen</h2><p>Gojo</p><p>Sukuna</p>",
            result);
    }

    [TestMethod]
    public void RenderFromString_NestedLoopsHaveSeparateScopes()
    {
        // Arrange
        var model = new
        {
            Items = new[] { "Outer" },
            InnerItems = new[] { "Inner" }
        };

        string template =
            "$foreach(var item in Items)" +
                "<p>${item}</p>" +
                "$foreach(var item in InnerItems)" +
                    "<p>${item}</p>" +
                "$endfor" +
                "<p>${item}</p>" +
            "$endfor";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual(
            "<p>Outer</p><p>Inner</p><p>Outer</p>",
            result);
    }

    [TestMethod]
    public void RenderFromString_InactiveConditionDoesNotAccessProperties()
    {
        // Arrange
        var model = new { IsActive = false };

        string template =
            "$if(IsActive)<p>${MissingProperty}</p>" +
            "$else<p>Inactive</p>$endif";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("<p>Inactive</p>", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyLoopDoesNotAccessItemProperties()
    {
        // Arrange
        var model = new { Items = Array.Empty<object>() };

        string template =
            "$foreach(var item in Items)" +
            "<p>${item.Name}</p>$endfor";

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("", result);
    }

    // Обработка ошибок

    [TestMethod]
    [DataRow("${Missing}")]
    [DataRow("${Card.Missing}")]
    [DataRow("$if(Name)<p>Text</p>$endif")]
    [DataRow("$foreach(var item in Name)<p>Text</p>$endfor")]
    [DataRow("$if(IsActive)<p>Text</p>")]
    [DataRow("$foreach(var item in Items)<p>Text</p>")]
    [DataRow("$else")]
    [DataRow("$endif")]
    [DataRow("$endfor")]
    [DataRow("$if()<p>Text</p>$endif")]
    [DataRow("$foreach(item in Items)<p>Text</p>$endfor")]
    [DataRow("${Name!}")]
    [DataRow("$if(IsActive)<p>Text</p>$endfor")]
    [DataRow("$if(IsActive)<p>A</p>$else<p>B</p>$else<p>C</p>$endif")]
    public void RenderFromString_InvalidTemplateThrowsException(
        string template)
    {
        // Arrange
        var model = new
        {
            Name = "Gojo",
            IsActive = true,
            Items = new[] { "Gojo", "Itachi" },
            Card = new { Name = "Gojo" }
        };

        // Act
        Action act = () => _renderer.RenderFromString(template, model);

        // Assert
        Assert.ThrowsExactly<InvalidOperationException>(act);
    }

    [TestMethod]
    public void RenderFromString_NullTemplateThrowsException()
    {
        // Arrange
        var model = new { Name = "Gojo" };

        // Act
        Action act = () => _renderer.RenderFromString(null!, model);

        // Assert
        Assert.ThrowsExactly<ArgumentNullException>(act);
    }

    [TestMethod]
    public void RenderFromString_NullModelThrowsException()
    {
        // Arrange
        string template = "<h1>${Name}</h1>";

        // Act
        Action act = () => _renderer.RenderFromString(template, null!);

        // Assert
        Assert.ThrowsExactly<ArgumentNullException>(act);
    }

    // Работа с файлами

    [TestMethod]
    public void RenderFromFile_RendersHtmlTemplate()
    {
        // Arrange
        string filePath = Path.GetTempFileName();

        try
        {
            File.WriteAllText(filePath, "<h1>${Name}</h1>");
            var model = new { Name = "Gojo" };

            // Act
            string result = _renderer.RenderFromFile(filePath, model);

            // Assert
            Assert.AreEqual("<h1>Gojo</h1>", result);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [TestMethod]
    public void RenderFromFile_MissingFileThrowsException()
    {
        // Arrange
        string filePath = Path.Combine(
            Path.GetTempPath(), Guid.NewGuid() + ".html");

        var model = new { Name = "Gojo" };

        // Act
        Action act = () => _renderer.RenderFromFile(filePath, model);

        // Assert
        Assert.ThrowsExactly<FileNotFoundException>(act);
    }

    [TestMethod]
    public void RenderToFile_SavesAndReturnsRenderedHtml()
    {
        // Arrange
        string inputFilePath = Path.GetTempFileName();
        string outputFilePath = inputFilePath + ".html";

        try
        {
            File.WriteAllText(inputFilePath, "<h1>${Name}</h1>");

            var model = new { Name = "Itachi" };
            string expected = "<h1>Itachi</h1>";

            // Act
            string result = _renderer.RenderToFile(
                inputFilePath, outputFilePath, model);

            // Assert
            Assert.IsTrue(File.Exists(outputFilePath));
            Assert.AreEqual(expected, result);
            Assert.AreEqual(expected, File.ReadAllText(outputFilePath));
        }
        finally
        {
            File.Delete(inputFilePath);
            File.Delete(outputFilePath);
        }
    }
}