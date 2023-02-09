//Tests written by Lindsey Peterson
using SpreadsheetUtilities;
using SS;

namespace SpreadsheetTests
{
    [TestClass]
    public class SpreadsheetTester
    {
        [TestMethod]
        public void ConstructorTester()
        {
            Spreadsheet ss = new();
        }

        [TestMethod]
        public void TestGetCellContentsEmpty()
        {
            Spreadsheet ss = new();
            Assert.AreEqual(ss.GetCellContents("a1"), "");
        }

        [TestMethod]
        public void TestGetCellContentsNotNull()
        {
            Spreadsheet ss = new();
            ss.SetCellContents("r4", "pizza");
            Assert.AreEqual(ss.GetCellContents("r4"), "pizza");
        }

        [TestMethod]
        public void TestGetNamesOfAllNonEmptyCells()
        {
            Spreadsheet ss = new();
            ss.SetCellContents("a1", "cat");
            ss.SetCellContents("b23", "tree");
            Assert.IsTrue(ss.GetNamesOfAllNonemptyCells().Contains("a1"));
            Assert.IsTrue(ss.GetNamesOfAllNonemptyCells().Contains("b23"));
        }

        [TestMethod]
        public void TestSetCellContentsNumber()
        {
            Spreadsheet ss = new();
            ss.SetCellContents("r3", 43.0);
            Assert.AreEqual(ss.GetCellContents("r3"), 43.0);
        }

        [TestMethod]
        public void TestSetCellContentsFormula()
        {
            Spreadsheet ss = new();
            ss.SetCellContents("a1", new Formula("t5+5"));
            Assert.IsTrue(ss.SetCellContents("t5", new Formula("3+5")).Contains("a1"));
        }

        [TestMethod]
        public void TestSetCellContentsReplace()
        {
            Spreadsheet ss = new();
            ss.SetCellContents("t4", new Formula("r3"));
            Assert.IsFalse(ss.SetCellContents("t4", 5.0).Contains("r3"));
        }

        [TestMethod]
        public void TestSetCellContentsString()
        {
            Spreadsheet ss = new();
            ss.SetCellContents("t3", "string");
            ss.SetCellContents("t3", "ouch");
            Assert.AreEqual(ss.GetCellContents("t3"), "ouch");
        }

        [TestMethod]
        [ExpectedException(typeof(CircularException))]
        public void TestErrorCircularDependency()
        {
            Spreadsheet ss = new();
            ss.SetCellContents("x", new Formula("e"));
            ss.SetCellContents("e", new Formula("u"));
            ss.SetCellContents("u", new Formula("x"));
        }

        [TestMethod]
        public void TestRemoveContentsOfCell()
        {
            Spreadsheet ss = new();
            ss.SetCellContents("v64", 45);
            ss.SetCellContents("v64", "");
            Assert.AreEqual(ss.GetCellContents("v64"), "");
        }

    }
}