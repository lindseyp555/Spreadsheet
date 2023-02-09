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
            cells.Remove(name);
            cells.Add(name, new Cell(name, number));
            depGraph.ReplaceDependees(name, new HashSet<string>());
            return GetCellsToRecalculate(name).ToHashSet();
        }

        /// <inheritdoc/>
        public override ISet<string> SetCellContents(string name, string text)
        {
            cells.Remove(name);
            cells.Add(name, new Cell(name, text));
            depGraph.ReplaceDependees(name, new HashSet<string>());
            return GetCellsToRecalculate(name).ToHashSet();
        }

        /// <inheritdoc/>
        public override ISet<string> SetCellContents(string name, Formula formula)
        {
            List<string> oldDependees = depGraph.GetDependees(name).ToList();
            List<string> dependees = formula.GetVariables().ToList();
            ISet<string> allDependees = new HashSet<string>();
            depGraph.ReplaceDependees(name, dependees);
            ///making sure we are not adding a circular dependency. If we are, set
            ///depGraph back to the way it was before.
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
            cells.Add(name, new Cell(name, formula));
            return allDependees;
        }

        /// <inheritdoc/>
        protected override IEnumerable<string> GetDirectDependents(string name)
        {
            return depGraph.GetDependents(name);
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
