using SpreadsheetUtilities;
using System.Globalization;
using System.Security.Cryptography;

namespace FormulaTests
{
    /// <summary>
    /// A class designed to thoroughly test the formula class
    /// </summary>
    [TestClass]
    public class FormulaTests
    {
        /// <summary>
        /// Should throw because of odd number of parentheses
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestMethodOddNumOfParentheses()
        {
            Formula testFormula = new Formula("(3");
        }

        /// <summary>
        /// Testing simple addition, should be 10
        /// </summary>
        [TestMethod]
        public void TestMethodSimpleAddition()
        {
            Formula testFormula = new Formula("5 + 5");
            Assert.AreEqual(10.0, testFormula.Evaluate(s => 3));
        }

        /// <summary>
        /// testing addition with three numbers and uneven spacing, as that should not have an effect
        /// </summary>
        [TestMethod]
        public void TestMethodThreeNumAddition()
        {
            Formula testFormula = new Formula("5 + 3+ 7");
            Assert.AreEqual(15.0, testFormula.Evaluate(s => 4));
        }

        /// <summary>
        /// Testing a simple addition but with a variable
        /// </summary>
        [TestMethod]
        public void TestAdditionWithVariable()
        {
            Formula testFormula = new Formula("A1 + 2");
            Assert.AreEqual(3.0, testFormula.Evaluate(s => 1));
        }

        /// <summary>
        /// Should throw exception when we have two operators in a row
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestTwoAddCharsInARow()
        {
            Formula testformula = new Formula("4++7");
        }

        /// <summary>
        /// should throw exception when an operator is the first token
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestPositiveNumber()
        {
            Formula testFormula = new Formula("+9");
        }

        /// <summary>
        /// should throw exception when an operator is the first token
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestNegativeNumber()
        {
            Formula testFormula = new Formula("-56");
        }

        /// <summary>
        /// should return error when we try to divide by zero. Note, not throwing exception
        /// </summary>
        [TestMethod]
        public void TestDivideByZero()
        {
            Formula testFormula = new Formula("5/0");
            Assert.IsInstanceOfType(testFormula.Evaluate(s => 5), typeof(FormulaError));
        }

        /// <summary>
        /// should return error when the variable does not have an assigned double value
        /// </summary>
        [TestMethod]
        public void TestInvalidVariable()
        {
            Formula testFormula = new Formula("sally4");
            Assert.IsInstanceOfType(testFormula.Evaluate(null), typeof(FormulaError));
        }

        /// <summary>
        /// testing a simple subtraction
        /// </summary>
        [TestMethod]
        public void TestSimpleSubtraction()
        {
            Formula testFormula = new Formula("5-4");
            Assert.AreEqual(testFormula.Evaluate(null), 1.0);
        }

        /// <summary>
        /// testing simple multiplication
        /// </summary>
        [TestMethod]
        public void TestSimpleMultiplication()
        {
            Formula testFormula = new Formula("7*6");
            Assert.AreEqual(testFormula.Evaluate(null), 42.0);
        }

        /// <summary>
        /// testing simple division
        /// </summary>
        [TestMethod]
        public void TestSimpleDivision()
        {
            Formula testFormula = new Formula("49/7");
            Assert.AreEqual(testFormula.Evaluate(null), 7.0);
        }

        /// <summary>
        /// testing that .Equals(), ==, and != all behave as expected
        /// </summary>
        [TestMethod]
        public void TestEqualityMethods()
        {
            Formula f1 = new Formula("4.0+6.0");
            Formula f2 = new Formula("4+6");
            Assert.IsTrue(f1 == f2);
            Assert.IsTrue(f1.Equals(f2));
            Assert.IsFalse(f1 != f2);
        }

        /// <summary>
        /// ensuring that we can calculate with a number in scientific notation
        /// </summary>
        [TestMethod]
        public void TestScientificNotation()
        {
            Formula f1 = new Formula("5e1 + 5");
            Assert.AreEqual(55.0, f1.Evaluate(null));
        }

        /// <summary>
        /// Testing that an even number of parentheses does not throw an exception
        /// </summary>
        [TestMethod]
        public void TestLotsOfParentheses()
        {
            Formula f1 = new Formula("((((8))))");
            Assert.AreEqual(8.0, f1.Evaluate(null));
        }

        /// <summary>
        /// testing that operations are performed in the right order
        /// </summary>
        [TestMethod]
        public void TestChangeParenthesesWithAddSubtract()
        {
            Formula f1 = new Formula("3-(9+7)");
            Assert.AreEqual(-13.0, f1.Evaluate(null));
            Formula f2 = new Formula("3-9+7");
            Assert.AreEqual(1.0, f2.Evaluate(null));
        }

        /// <summary>
        /// testing that we cannot divide by zero when the zero is inside parentheses
        /// </summary>
        [TestMethod]
        public void TestDivideByZeroWithParentheses()
        {
            Formula f1 = new Formula("2/(4-4)");
            Assert.IsInstanceOfType(f1.Evaluate(null), typeof(FormulaError));
        }

        /// <summary>
        /// testing that we cannot divide by zero when the zero is a variable
        /// </summary>
        [TestMethod]
        public void TestDivideByZeroWithVariable()
        {
            Formula f1 = new Formula("6/a4");
            Assert.IsInstanceOfType(f1.Evaluate(s => 0), typeof(FormulaError));
        }

        /// <summary>
        /// testing that we cannot create a formula with an empty string
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestEmptyFormula()
        {
            Formula f1 = new Formula("");
        }

        /// <summary>
        /// testing that an exception is thrown when two numbers are next to each other
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestNumsNextToEachOther()
        {
            Formula f1 = new Formula("5 4");
        }

        /// <summary>
        /// testing that an exception is thrown when there is an extra right parenthesis
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestExtraRightParentheses()
        {
            Formula f1 = new Formula("(9-5))");
        }

        /// <summary>
        /// testing that operations happen in the correct order
        /// </summary>
        [TestMethod]
        public void TestMultiplySomethingInParentheses()
        {
            Formula f1 = new Formula("5*(2+3)");
            Assert.AreEqual(25.0, f1.Evaluate(null));
        }

        /// <summary>
        /// testing that an exception is thrown when a token is bad
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestBadToken()
        {
            Formula f1 = new Formula("4 + 3# * 7");
        }

        /// <summary>
        /// testing that the last token rule holds: it can only be a number/variable or closing parenthesis
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FormulaFormatException))]
        public void TestBadLastToken()
        {
            Formula f1 = new Formula("variable4 + 5(");
        }

        /// <summary>
        /// testing getVariables method
        /// </summary>
        [TestMethod]
        public void TestGetVariables()
        {
            Formula f1 = new Formula("a1 + a2 * a3");
            List<string> variables = f1.GetVariables().ToList();
            Assert.IsTrue(variables.Contains("a1"));
            Assert.IsTrue(variables.Contains("a2"));
            Assert.IsTrue(variables.Contains("a3"));
            Assert.IsFalse(variables.Contains("a4"));
        }

        /// <summary>
        /// testing that .Equals behaves as expected
        /// </summary>
        [TestMethod]
        public void TestEqualsFalse()
        {
            Formula f1 = new Formula("toy6 + 8");
            String str = "toy6 + 8";
            String nul = null;
            Assert.IsFalse(f1.Equals(str));
            Assert.IsFalse(f1.Equals(nul));
        }

        /// <summary>
        /// testing that equal formulas have the same hash code
        /// </summary>
        [TestMethod]
        public void TestHashCodesForEqualFormulas()
        {
            Formula f1 = new Formula("4+5");
            Formula f2 = new Formula("0.4e1+5.000");
            Assert.AreEqual(f1.GetHashCode(), f2.GetHashCode());
        }

        /// <summary>
        /// testing a lot of operations in a row
        /// </summary>
        [TestMethod]
        public void TestLongFormula()
        {
            Formula f1 = new Formula("2 + 5 / 1 * 6 + 3 - 9");
            Assert.AreEqual(26.0, f1.Evaluate(null));
        }

    }
}