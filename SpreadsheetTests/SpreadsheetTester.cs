//Tests written by Lindsey Peterson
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
            Assert.AreEqual(ss.GetCellContents("a1"), "pizza");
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
    }
}