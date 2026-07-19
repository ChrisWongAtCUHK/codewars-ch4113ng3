namespace Solution.Tests;

public class SolutionTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void SampleTest()
    {
        Assert.That(Kata.Nerdify("Fund4m3nt41s"), Is.EqualTo("Fund4m3nt41s"));
        Assert.That(Kata.Nerdify("Seven"), Is.EqualTo("S3v3n"));
        Assert.That(Kata.Nerdify("Los Angeles"), Is.EqualTo("Los 4ng313s"));
        Assert.That(Kata.Nerdify("Seoijselawuue"), Is.EqualTo("S3oijs314wuu3"));
    }

    [Test]
    public void ErrorTest()
    {
        Assert.That(() => Kata.Nerdify(null), Throws.TypeOf(typeof(ArgumentNullException)));
    }
}
