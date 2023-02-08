//implementation added by Lindsey Peterson, February 2023
using SpreadsheetUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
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

        /// <summary>
        /// Creates a new spreadsheet with an empty dependency graph and empty cell dictionary.
        /// </summary>
        public Spreadsheet() 
        {
            depGraph = new();
            cells = new();
        }

        ///<inheritdoc/>
        public override object GetCellContents(string name)
        {
            if (!cells.ContainsKey(name))
            {
                return "";
            }
            return cells[name].contents;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetNamesOfAllNonemptyCells()
        {
            Dictionary<string, Cell>.KeyCollection keys = cells.Keys; ///learn.microsoft.com for details on dictionary API
            return keys.ToList();
        }

        /// <inheritdoc/>
        public override ISet<string> SetCellContents(string name, double number)
        {
            cells[name].contents = number;
            return GetAllDependees(name);
        }

        /// <inheritdoc/>
        public override ISet<string> SetCellContents(string name, string text)
        {
            cells[name].contents = text;
            return GetAllDependees(name);
        }

        /// <inheritdoc/>
        public override ISet<string> SetCellContents(string name, Formula formula)
        {
            cells[name].contents = formula;
            List<string> dependees = formula.GetVariables().ToList();
            foreach (string dependee in dependees)
            {
                depGraph.AddDependency(name, dependee);
            }
            return GetAllDependees(name);
        }

        /// <inheritdoc/>
        protected override IEnumerable<string> GetDirectDependents(string name)
        {
            return depGraph.GetDependees(name);
        }
        
        /// <summary>
        /// gets the list of all dependees of a cell, meant to be used in the SetCellContents methods.
        /// </summary>
        /// <returns>The set of all dependees of a cell</returns>
        private ISet<string> GetAllDependees(string name)
        {
            HashSet<string> allDependees = new();
            return allDependees;
        }
        
    }

    /// <summary>
    /// An object that contains the name and the contents of a single cell in a spreadsheet.
    /// </summary>
    internal class Cell
    {
        internal string name;
        internal object contents;
        internal Cell(string name, object contents)
        {
            this.name = name;
            this.contents = contents;
        }
    }
}
