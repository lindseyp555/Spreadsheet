/// <summary>
/// Author:    Lindsey Peterson
/// Partner:   None
/// Date:      2/13/2023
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
///    A spreadsheet class that holds cells and data inside the cells. Uses
///    formula class and dependency graph class to keep track of dependencies and cell
///    contents.
/// </summary>
using SpreadsheetUtilities;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Net.Sockets;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace SS
{

    /// <summary>
    /// A class designed to hold data in a spreadsheet.
    /// </summary>
    public class Spreadsheet : AbstractSpreadsheet
    {
        private DependencyGraph depGraph = new();
        private Dictionary<string, Cell> cells = new();
        private HashSet<string> nonEmptyCells = new();

        public override bool Changed { get; protected set; }

        /// <summary>
        /// Creates a new spreadsheet with an empty dependency graph and empty cell dictionary.
        /// Has default version, normalizer, and isValid Func.
        /// </summary>
        public Spreadsheet() : base(s => true, s => s, "default")
        {
            Changed = false;
        }
            
        /// <summary>
        /// Creates a new spreadsheet with version, isValid and Normalize funcs specified by the user. 
        /// </summary>
        public Spreadsheet(Func<string, bool> isValid, Func<string, string> normalize, string version) :
            base(isValid, normalize, version)
        {
            Changed = false;
        }

        /// <summary>
        /// Creates a new spreadsheet by opening an existing file, whose name is specified by the user.
        /// User can input isValid and Normalize funcs as well as the version. Throws an exception if the
        /// version in the Xml file is not the same as the inputted version
        /// </summary>
        /// <exception cref="SpreadsheetReadWriteException"></exception>
        public Spreadsheet(string filepath, Func<string, bool> isValid, Func<string, string> normalize, string version) :
            base(isValid, normalize, version)
        {
            if (!(GetSavedVersion(filepath) == version))
            {
                throw new SpreadsheetReadWriteException("incorrect version");
            }
            else
            {
                string versionstr = "";
                string cellName = "";
                string cellContents = "";
                using (XmlReader reader = XmlReader.Create(filepath))
                {
                    while (reader.Read()) ///used forStudents repo on github for help doing this
                    {
                        if (reader.IsStartElement())
                        {
                            switch (reader.Name)
                            {
                                case "Spreadsheet":
                                    versionstr = reader["version"];
                                    if (versionstr == null)
                                    {
                                        throw new SpreadsheetReadWriteException("version not found");
                                    }
                                    break;

                                case "cells":
                                    break;

                                case "cell":
                                    break;

                                case "name":
                                    reader.Read();
                                    cellName = reader.Value;
                                    break;

                                case "contents":
                                    reader.Read();
                                    cellContents = reader.Value;
                                    SetContentsOfCell(cellName, cellContents);
                                    break;
                            }
                        }
                    }
                }
            }
            Changed = false;
        }

        ///<inheritdoc/>
        public override object GetCellContents(string name)
        {
            CheckValidCellName(name);
            if (!cells.ContainsKey(name))
            {
                return "";
            }
            return cells[name].contents;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetNamesOfAllNonemptyCells()
        {
            return nonEmptyCells;
        }

        /// <inheritdoc/>
        protected override IList<string> SetCellContents(string name, double number)
        {
            name = Normalize(name);
            CheckValidCellName(name);
            ///get rid of any old data that may exist, then add the new data
            cells.Remove(name);
            nonEmptyCells.Add(name);
            cells.Add(name, new Cell(name, number));
            depGraph.ReplaceDependees(name, new HashSet<string>());
            return GetCellsToRecalculate(name).ToList();
        }

        /// <inheritdoc/>
        protected override IList<string> SetCellContents(string name, string text)
        {
            name = Normalize(name);
            CheckValidCellName(name);
            ///setting cell contents may overwrite old data, so get rid of any old data that may exist
            cells.Remove(name);
            if (text == "") ///setting contents does not automatically mean it is a nonempty cell, so checking for that
            {
                nonEmptyCells.Remove(name);
            }
            else
            {
                nonEmptyCells.Add(name);
            }
            ///then add new data
            cells.Add(name, new Cell(name, text));
            depGraph.ReplaceDependees(name, new HashSet<string>());
            return GetCellsToRecalculate(name).ToList();
        }

        /// <inheritdoc/>
        protected override IList<string> SetCellContents(string name, Formula formula)
        {
            name = Normalize(name);
            CheckValidCellName(name);
            ///making sure we are not adding a circular dependency. If we are, set
            ///depGraph back to the way it was before. This is the purpose of oldDependees
            ///and the try catch blocks.
            List<string> oldDependees = depGraph.GetDependees(name).ToList();
            List<string> dependees = formula.GetVariables().ToList();
            ISet<string> allDependees = new HashSet<string>();
            depGraph.ReplaceDependees(name, dependees);
            try
            {
                allDependees = GetCellsToRecalculate(name).ToHashSet();
            }
            catch
            {
                depGraph.ReplaceDependees(name, oldDependees);
                throw;
            }
            cells.Remove(name);
            nonEmptyCells.Add(name);
            cells.Add(name, new Cell(name, formula));
            return allDependees.ToList();
        }

        /// <inheritdoc/>
        protected override IEnumerable<string> GetDirectDependents(string name)
        {
            name = Normalize(name);
            return depGraph.GetDependents(name);
        }

        /// <summary>
        /// checks if a cell name is a valid form.
        /// </summary>
        /// <param name="name">the cell name inputted by the user</param>
        /// <exception cref="InvalidNameException">if the name does not match the pattern</exception>
        private void CheckValidCellName(string name)
        {
            if (!Regex.IsMatch(name, @"^[a-zA-Z]+\d+$") || name == null)
            {
                throw new InvalidNameException();
            }
        }

        /// <inheritdoc/>
        public override object GetCellValue(string name)
        {
            name = Normalize(name);
            return cells[name].value;
        }

        /// <summary>
        /// Finds the value of a cell and returns it, or throws an exception if not a number.
        /// Meant to be used when evaluating a formula, hence the restriction to double type.
        /// </summary>
        /// <param name="name">The name of the cell whose value we want</param>
        /// <returns>the value inside the cell</returns>
        /// <exception cref="ArgumentException">thrown if value is not a double</exception>
        private double GetCellValueLookup(string name)
        {
            name = Normalize(name);
            object cellValue = GetCellValue(name);
            if (cellValue is double doub)
            {
                return doub;
            }
            else
            {
                throw new ArgumentException();
            }
        }

        /// <summary>
        /// Adds contents to a cell by determining first if the contents is a number, string, or formula. Then calls
        /// the proper SetCellContents method.
        /// </summary>
        /// <param name="name">The name of the cell we are adding to</param>
        /// <param name="content">The thing we are adding to the cell</param>
        /// <returns>A list consisting of the cell name and all of its dependents.</returns>
        public override IList<string> SetContentsOfCell(string name, string content)
        {
            name = Normalize(name);
            Changed = true;
            List<string> cellsToRecalculate = new();
            if (Double.TryParse(content, out double resultDoub))
            {
                cellsToRecalculate = SetCellContents(name, resultDoub).ToList();
            }
            else if (content.StartsWith("="))
            {
                cellsToRecalculate = SetCellContents(name, new Formula(content[1..])).ToList(); ///educative.io for substring info
            }
            else
            {
                cellsToRecalculate = SetCellContents(name, content).ToList();
            }
            foreach (string cell in cellsToRecalculate)
            {
                object obj = cells[cell].contents;
                if (obj is Formula form)
                {
                    cells[cell].value = form.Evaluate(GetCellValueLookup); ///figure out lookup
                }
            }
            return cellsToRecalculate;
        }

        /// <inheritdoc/>
        public override string GetSavedVersion(string filename)
        {
            string versionstr = "";
            using (XmlReader reader = XmlReader.Create(filename))
            {
                while (reader.Read())
                {
                    if (reader.IsStartElement()) 
                    {
                        switch (reader.Name)
                        {
                            case "Spreadsheet":
                                versionstr = reader["version"];
                                if (versionstr == null)
                                {
                                    throw new SpreadsheetReadWriteException("version not found");
                                }
                                break;
                        }
                    }
                }
                return versionstr;
            }
        }

        /// <inheritdoc/>
        public override void Save(string filename) ///csharp.net-tutorials.com for help using XmlWriter class
        {
            XmlWriterSettings settings = new();
            settings.Indent = true;
            settings.IndentChars = "   ";

            using(XmlWriter writer = XmlWriter.Create(filename))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Spreadsheet");
                writer.WriteAttributeString("version", Version);

                writer.WriteStartElement("cells");
                foreach (string cellName in nonEmptyCells)
                {
                    cells[cellName].WriteXml(writer);
                }
                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
            Changed = false;
        }

        /// <summary>
        /// An object that contains the name and the contents of a single cell in a spreadsheet.
        /// </summary>
        private class Cell
        {
            public string name;
            public object contents;
            public object value;
            public Cell(string name, string contents)
            {
                this.name = name;
                this.contents = contents;
                this.value = contents;
            }

            public Cell(string name, double contents)
            {
                this.name = name;
                this.contents = contents;
                this.value = contents;
            }

            public Cell(string name, Formula contents)
            {
                this.name = name;
                this.contents = contents;
                value = contents.ToString();
            }

            public void WriteXml(XmlWriter writer)
            {
                writer.WriteStartElement("cell");
                writer.WriteElementString("name", this.name);
                if (contents is Formula)
                {
                    writer.WriteElementString("contents", "=" + this.contents.ToString());
                }
                else
                {
                    writer.WriteElementString("contents", this.contents.ToString());
                }
                writer.WriteEndElement();
            }
        }
    }
}
