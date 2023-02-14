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
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SS
{
    /// <summary>
    /// A class designed to hold data in a spreadsheet.
    /// </summary>
    public class Spreadsheet : AbstractSpreadsheet
    {
        private DependencyGraph depGraph;
        private Dictionary<string, Cell> cells;
        private HashSet<string> nonEmptyCells;

        public override bool Changed { get => throw new NotImplementedException(); protected set => throw new NotImplementedException(); }

        /// <summary>
        /// Creates a new spreadsheet with an empty dependency graph and empty cell dictionary.
        /// </summary>
        public Spreadsheet() 
        {
            depGraph = new();
            cells = new();
            nonEmptyCells = new();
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
        public override ISet<string> SetCellContents(string name, double number)
        {
            CheckValidCellName(name);
            ///get rid of any old data that may exist, then add the new data
            cells.Remove(name);
            nonEmptyCells.Add(name);
            cells.Add(name, new Cell(name, number));
            depGraph.ReplaceDependees(name, new HashSet<string>());
            return GetCellsToRecalculate(name).ToHashSet();
        }

        /// <inheritdoc/>
        protected override IList<string> SetCellContents(string name, string text)
        {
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
            return depGraph.GetDependents(name);
        }

        /// <summary>
        /// checks if a cell name is a valid form.
        /// </summary>
        /// <param name="name">the cell name inputted by the user</param>
        /// <exception cref="InvalidNameException">if the name does not match the pattern</exception>
        private void CheckValidCellName(string name)
        {
            if (!Regex.IsMatch(name, @"^[a-zA-Z_]+\d*$") || name == null)
            {
                throw new InvalidNameException();
            }
        }

        public override object GetCellValue(string name)
        {
            throw new NotImplementedException();
        }

        public override IList<string> SetContentsOfCell(string name, string content)
        {
            throw new NotImplementedException();
        }

        public override string GetSavedVersion(string filename)
        {
            throw new NotImplementedException();
        }

        public override void Save(string filename)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// An object that contains the name and the contents of a single cell in a spreadsheet.
        /// </summary>
        private class Cell
        {
            public string name;
            public object contents;
            public Cell(string name, object contents)
            {
                this.name = name;
                this.contents = contents;
            }
        }
    }
}
