namespace Violty.Globalization.Tests;

internal static class EuropeanTestAssertions
{
    internal static void AssertNames(BaseEuropeDynastyInfo info)
    {
        Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationLatin));
        Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationGreek));
        Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationEnglish));
        Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationFrench));
        Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationGerman));
        Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationItalian));
        Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationRussian));
        Assert.IsFalse(string.IsNullOrWhiteSpace(info.HistoriographicalDesignationChinese));
    }
}
