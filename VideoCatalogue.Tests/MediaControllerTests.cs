using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Text;
using VideoCatalogue.Controllers;
using VideoCatalogue.Interfaces;
using VideoCatalogue.Models;

namespace VideoCatalogue.Tests
{
    public class MediaControllerTests
    {
        private Mock<IFileSystem> mockFileSystem;
        private readonly MediaController SUT;

        public MediaControllerTests()
        {
            mockFileSystem = new Mock<IFileSystem>();
            SUT = new MediaController(mockFileSystem.Object);
        }

        [Fact]
        public void TestGet()
        {
            // Arrange
            var mp4List = new[] { "aaa.mp4", "bbb.mp4" };
            mockFileSystem
                .Setup(fs => fs.EnumerateFiles(It.IsAny<string>(), "*.mp4", SearchOption.TopDirectoryOnly))
                .Returns(mp4List);

            // Act
            var result = SUT.Get();

            // Assert
            Assert.NotNull(result);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<MediaModel>>(okResult.Value);

            Assert.Equal(mp4List.Length, value.Count());

        }

        [Fact]
        public async Task TestPost_NullFile()
        {
            // Arrange

            // Act
            var result = await SUT.Post([]);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task TestPost_ZeroLengthFile()
        {
            // Arrange
            var file = CreateFakeFormFile("aaa.mp4", "");
            var fileLength = file.Length;

            // Act
            var result = await SUT.Post([file]);

            // Assert
            Assert.Equal(0, fileLength);
            Assert.NotNull(result);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task TestPost_ExceedLimitFile()
        {
            // Arrange
            var file = CreateFakeFormFile("aaa.mp4", "aaa", "video/mp4", SUT.GetMaxBytes() + 1);

            // Act
            var result = await SUT.Post([file]);

            // Assert
            Assert.True(209_715_200 < file.Length);
            Assert.NotNull(result);

            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(StatusCodes.Status413PayloadTooLarge, objectResult.StatusCode);
        }

        [Fact]
        public async Task TestPost_ExceedLimitFiles()
        {
            // Arrange
            var file1 = CreateFakeFormFile("aaa.mp4", "aaa", "video/mp4", SUT.GetMaxBytes() - 100);
            var file2 = CreateFakeFormFile("bbb.mp4", "bbb", "video/mp4", 101);

            // Act
            var result = await SUT.Post([file1, file2]);

            // Assert
            Assert.True(209_715_200 > file1.Length);
            Assert.True(209_715_200 > file2.Length);

            Assert.NotNull(result);
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(StatusCodes.Status413PayloadTooLarge, objectResult.StatusCode);
        }

        [Fact]
        public async Task TestPost_FileFormatNotMp4()
        {
            // Arrange
            var file = CreateFakeFormFile("aaa.txt", "aaa");

            // Act
            var result = await SUT.Post([file]);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task TestPost_ShouldReturnOk()
        {
            // Arrange
            var file = CreateFakeFormFile("aaa.mp4", "aaa");

            // Act
            var result = await SUT.Post([file]);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result);
        }




        // helper
        private static FormFile CreateFakeFormFile(string fileName, string content, string contentType = "video/mp4", long byteSize = -1)
        {
            var bytes = Encoding.UTF8.GetBytes(content);
            var stream = new MemoryStream(bytes);
            var file = new FormFile(stream, 0, byteSize == -1 ? bytes.Length : byteSize, "files", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = contentType
            };
            return file;
        }

    }
}