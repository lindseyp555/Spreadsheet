/// <summary>
/// Author:    Lindsey Peterson
/// Partner:   None
/// Date:      2/19/2023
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
using System.Xml;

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
            ss.SetContentsOfCell("x2", "=e2");
            ss.SetContentsOfCell("e2", "=u2");
            ss.SetContentsOfCell("u2", "=x2");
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
            Spreadsheet ss = new(s => true, s => s, "default");
            ss.SetContentsOfCell("a1", "");
            Assert.IsFalse(ss.GetNamesOfAllNonemptyCells().Contains("a1"));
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

        [TestMethod]
        public void FirstTestSave()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("A4", "yikes");
            ss.Save("testingFirstSave.xml");
            Assert.AreEqual(ss.GetSavedVersion("testingFirstSave.xml"), "default");
            Spreadsheet ss2 = new("testingFirstSave.xml", s => true, s => s, "default");
            Assert.AreEqual(ss2.GetCellContents("A4"), "yikes");
        }

        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestWrongVersionConstructor4Params()
        {
            Spreadsheet ss = new();
            Spreadsheet ss2 = new("testingFirstSave.xml", s => true, s => s, "wrongVersion");
        }

        [TestMethod]
        public void StressTest1()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("A4", "=5+5");
            Assert.AreEqual(10.0, ss.GetCellValue("A4"));
            Assert.IsTrue(ss.Changed);
            ss.Save("secondFileTest.xml");
            Assert.IsFalse(ss.Changed);
            ss.SetContentsOfCell("E5", "78");
            ss.SetContentsOfCell("R8", "=E5+2");
            Assert.IsTrue(ss.Changed);
            Assert.AreEqual(ss.GetCellValue("R8"), 80.0);
            ss.Save("secondFileTest.xml");
            Assert.IsFalse(ss.Changed);

            Spreadsheet ss2 = new("secondFileTest.xml", s => true, s => s, "default");
            Assert.AreEqual(ss2.GetCellValue("R8"), 80.0);
            Assert.AreEqual(ss.GetCellContents("R8"), new Formula("E5 + 2"));
            ss2.SetContentsOfCell("E5", "50");
            Assert.AreEqual(ss2.GetCellValue("R8"), 52.0);

            Spreadsheet ss3 = new("secondFileTest.xml", s => true, s => s, "default");
            Assert.AreEqual(ss3.GetCellValue("E5"), 78.0);
            ss3.SetContentsOfCell("E6", "first");
            ss3.SetContentsOfCell("E7", "second");
            ss3.SetContentsOfCell("E8", "=1+1");
            ss3.SetContentsOfCell("E9", "43");
            ss3.SetContentsOfCell("E10", "ouch");
            ss3.Save("secondFileTest.xml");

            Spreadsheet ss4 = new("secondFileTest.xml", s => true, s => s, "default");
            Assert.AreEqual(ss4.GetCellValue("E6"), "first");
            Assert.AreEqual(ss4.GetCellValue("E7"), "second");
            Assert.AreEqual(ss4.GetCellValue("E8"), 2.0);
            Assert.AreEqual(ss4.GetCellValue("E9"), 43.0);
            Assert.AreEqual(ss4.GetCellValue("E10"), "ouch");
        }

        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestBadXml()
        {
            using (XmlWriter writer = XmlWriter.Create("BadXmlExample.xml"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Spreadsheet");
                writer.WriteAttributeString("version", "default");
                writer.WriteStartElement("cells");
                writer.WriteElementString("name", "A4");
                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            Spreadsheet ss = new("BadXmlExample.xml", s => true, s => s, "default");
        }

        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestGetVersionNonExistentFile()
        {
            Spreadsheet ss = new();
            ss.GetSavedVersion("/nonexistentdirectory/filename/file.xml");
        }

        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestEmptyVersion()
        {
            Spreadsheet ss = new();
            using (XmlWriter writer = XmlWriter.Create("testEmptyVersion.xml"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Spreadsheet");
                writer.WriteStartAttribute("version");
                writer.WriteEndAttribute();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            ss.GetSavedVersion("testEmptyVersion.xml");
        }

        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestNullVersion()
        {
            Spreadsheet ss = new();
            using (XmlWriter writer = XmlWriter.Create("testNullVersion.xml"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Spreadsheet");
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            ss.GetSavedVersion("testNullVersion.xml");
        }

        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestBadSaveLocation()
        {
            Spreadsheet ss = new();
            ss.SetContentsOfCell("A1", "test");
            ss.Save("/nonexistentdirectory/filename/file.xml");
        }

        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestCellOutsideCellsCollection()
        {
            using (XmlWriter writer = XmlWriter.Create("testCellOutsideCellsCollection.xml"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Spreadsheet");
                writer.WriteAttributeString("version", "default");
                writer.WriteStartElement("cell");
                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            Spreadsheet ss2 = new("testCellOutsideCellsCollection.xml", s => true, s => s, "default");
        }

        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestBadCellNameInFile()
        {
            using (XmlWriter writer = XmlWriter.Create("testBadCellName.xml"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Spreadsheet");
                writer.WriteAttributeString("version", "default");
                writer.WriteStartElement("cells");
                writer.WriteStartElement("cell");
                writer.WriteElementString("name", "b");
                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            Spreadsheet ss2 = new("testBadCellName.xml", s => true, s => s, "default");
        }

        [TestMethod]
        [ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void TestContentsWithoutName()
        {
            using (XmlWriter writer = XmlWriter.Create("testContentsWithoutName.xml"))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Spreadsheet");
                writer.WriteAttributeString("version", "default");
                writer.WriteStartElement("cells");
                writer.WriteStartElement("cell");
                writer.WriteElementString("contents", "woah");
                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            Spreadsheet ss2 = new("testContentsWithoutName.xml", s => true, s => s, "default");
        }

        [TestMethod]
        public void TestNormalize()
        {
            Spreadsheet ss = new(s => true, s => "A1", "default");
            ss.SetContentsOfCell("a", "testing");
            Assert.AreEqual(ss.GetCellContents("a"), "testing");
        }

        [TestMethod]
        public void TestValueOfEmptyCell()
        {
            Spreadsheet ss = new();
            Assert.AreEqual("", ss.GetCellValue("A1"));
        }
    }
}