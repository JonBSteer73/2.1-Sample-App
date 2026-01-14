namespace ExampleApplication.Tests
{
    [TestClass]
    public class SkuValidatorTests
    {
        [TestInitialize]
        public void Setup()
        {
        }

        [TestMethod]
        [DataRow("ABC-1234")]
        [DataRow("XYZ-0001")]
        public void IsValid_WhenSkuMatchesPattern_ReturnsTrue(string sku)
        {
            Assert.IsTrue(SkuValidator.IsValid(sku));
        }

        [TestMethod]
        [DataRow("")]
        [DataRow(" ")]
        [DataRow(null)]
        [DataRow("AB-1234")]     // too short
        [DataRow("ABCD-1234")]   // too long
        [DataRow("ABC1234")]     // missing hyphen
        [DataRow("ABC-12A4")]    // non-digit
        [DataRow("abc-1234")]    // incorrect casing
        public void IsValid_WhenSkuIsInvalid_ReturnsFalse(string sku)
        {
            Assert.IsFalse(SkuValidator.IsValid(sku));
        }
    }
}