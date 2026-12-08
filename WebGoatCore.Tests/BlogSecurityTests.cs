using System;
using WebGoatCore.Models;
using Xunit;

namespace WebGoatCore.Tests
{
    public class BlogSecurityTests
    {
        [Fact]
        public void BlogContent_ValidText_CreatesObject()
        {
            // Arrange & Act
            var content = new BlogContent("Tak for et rigtig godt indlæg!");

            // Assert
            Assert.Equal("Tak for et rigtig godt indlæg!", content.Value);
        }

        [Theory]
        [InlineData("<script>alert('XSS')</script>")]
        [InlineData("<img src=x onerror=alert(1)>")]
        [InlineData("<b>Bold HTML</b>")]
        public void BlogContent_HtmlOrScriptInput_ThrowsArgumentException(string maliciousInput)
        {
            // Act & Assert (Verificerer Misbrugstilfælde MC-03 afvises ved tillidsgrænsen)
            Assert.Throws<ArgumentException>(() => new BlogContent(maliciousInput));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void BlogContent_EmptyOrWhitespace_ThrowsArgumentException(string? emptyInput)
        {
            Assert.Throws<ArgumentException>(() => new BlogContent(emptyInput));
        }

        [Fact]
        public void BlogContent_ExceedsCommentMaxLength_ThrowsArgumentException()
        {
            var tooLongText = new string('a', BlogContent.CommentMaxLength + 1);

            Assert.Throws<ArgumentException>(() =>
                new BlogContent(tooLongText, BlogContent.CommentMaxLength));
        }

        [Fact]
        public void BlogResponse_InvalidEntryId_ThrowsArgumentOutOfRangeException()
        {
            // Verificerer objektinvarians på BlogResponse
            var validContent = new BlogContent("Gyldig kommentar", BlogContent.CommentMaxLength);

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new BlogResponse(0, "Anonymous", validContent, DateTime.Now));
        }
    }
}
