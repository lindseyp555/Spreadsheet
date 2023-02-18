/// <summary>
/// Author:    Lindsey Peterson
/// Partner:   None
/// Date:      2/9/2023
/// Course:    CS 3500, University of Utah, School of Computing
/// Copyright: CS 3500 and Lindsey Peterson - This work may not 
///            be copied for use in Academic Coursework.
///
/// I, Lindsey Peterson, certify that I wrote this code from scratch and
/// did not copy it in part or whole from another source.  All 
/// references used in the completion of the assignments are cited 
/// in my README file.
///
/// File Contents
///
///    Tests to thoroughly check the implementation in the Spreadsheet class.
/// </summary>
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
            ss.SetContentsOfCell("r4", "pizza");
            Assert.AreEqual(ss.GetCellContents("r4"), "pizza");
        }

        [TestMethod]
        public void TestGetNamesOfAllNonEmptyCells()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("a1", "cat");
            ss.SetContentsOfCell("b23", "tree");
            Assert.IsTrue(ss.GetNamesOfAllNonemptyCells().Contains("a1"));
            Assert.IsTrue(ss.GetNamesOfAllNonemptyCells().Contains("b23"));
        }

        [TestMethod]
        public void TestSetCellContentsNumber()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("r3", "43");
            Assert.AreEqual(ss.GetCellContents("r3"), 43.0);
        }

        [TestMethod]
        public void TestSetCellContentsFormula()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("a1", "=t5+5");
            Assert.IsTrue(ss.SetContentsOfCell("t5", "=3+5").Contains("a1"));
        }

        [TestMethod]
        public void TestSetCellContentsReplace()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("t4", "=r3");
            Assert.IsFalse(ss.SetContentsOfCell("t4", "5").Contains("r3"));
        }

        [TestMethod]
        public void TestSetCellContentsString()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("t3", "string");
            ss.SetContentsOfCell("t3", "ouch");
            Assert.AreEqual(ss.GetCellContents("t3"), "ouch");
        }

        [TestMethod]
        [ExpectedException(typeof(CircularException))]
        public void TestErrorCircularDependency()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("x", "=e");
            ss.SetContentsOfCell("e", "=u");
            ss.SetContentsOfCell("u", "=x");
        }

        [TestMethod]
        public void TestRemoveContentsOfCell()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("v64", "45");
            ss.SetContentsOfCell("v64", "");
            Assert.AreEqual(ss.GetCellContents("v64"), "");
        }

        [TestMethod]
        public void TestReturnOfSetContents()
        {
            Spreadsheet ss = new();
            Assert.IsTrue(ss.SetContentsOfCell("a1", "=5*5").Count == 1);
            Assert.IsTrue(ss.SetContentsOfCell("b2", "cat").Count == 1);
            Assert.IsTrue(ss.SetContentsOfCell("c3", "55").Count == 1);
        }

        [TestMethod]
        public void TestEmptyIsEmpty()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("a1", "");
            Assert.IsFalse(ss.GetNamesOfAllNonemptyCells().Contains("a1"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestSetCellContentsNullFormula()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("f4", "");
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestSetCellContentsBadName()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("4", "85");
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void TestGetContentsBadName()
        {
            Spreadsheet ss = new();
            ss.GetCellContents("4");
        }
    }
}