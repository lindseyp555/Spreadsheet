using SpreadsheetUtilities;

namespace FormulaTests
{
    /// <summary>
    /// A class designed to thoroughly test the formula class
    /// </summary>
    [TestClass]
    public class FormulaTests
    {
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestMethodOddNumOfParentheses()
        {
            Formula testFormula = new Formula("(3");
        }

        [TestMethod]
        public void TestMethodSimpleAddition()
        {
            Formula testFormula = new Formula("5 + 5");
            Assert.AreEqual(10.0, testFormula.Evaluate(s => 3));
        }
    }
}