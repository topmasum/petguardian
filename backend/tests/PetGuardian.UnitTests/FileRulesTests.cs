using System.Text;
using PetGuardian.Domain.Media;

namespace PetGuardian.UnitTests;

public class FileRulesTests
{
    [Fact]
    public void Jpeg_IsDetected() =>
        Assert.Equal("image/jpeg", FileRules.DetectContentType([0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10]));

    [Fact]
    public void Png_IsDetected() =>
        Assert.Equal("image/png", FileRules.DetectContentType([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00]));

    [Fact]
    public void Webp_IsDetected() =>
        Assert.Equal("image/webp", FileRules.DetectContentType(Encoding.ASCII.GetBytes("RIFF\0\0\0\0WEBPVP8 ")));

    [Fact]
    public void Pdf_IsDetected() =>
        Assert.Equal("application/pdf", FileRules.DetectContentType(Encoding.ASCII.GetBytes("%PDF-1.7\n")));

    [Fact]
    public void ExeRenamedToJpg_IsRejected() =>
        Assert.Null(FileRules.DetectContentType(Encoding.ASCII.GetBytes("MZ\x90\0\x03\0\0\0")));

    [Fact]
    public void TooShort_IsRejected() => Assert.Null(FileRules.DetectContentType([0xFF, 0xD8]));

    [Theory]
    [InlineData("image/jpeg", ".jpg")]
    [InlineData("image/png", ".png")]
    [InlineData("application/pdf", ".pdf")]
    public void Extension_MatchesType(string type, string extension) => Assert.Equal(extension, FileRules.Extension(type));

    [Fact]
    public void PdfIsNotAllowedAsImage() => Assert.DoesNotContain("application/pdf", FileRules.ImageTypes);
}
