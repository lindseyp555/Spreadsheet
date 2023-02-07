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
    /// 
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public override object GetCellContents(string name)
        {
            if (cells[name] == null)
            {
                return "";
            }
            return cells[name].contents;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<string> GetNamesOfAllNonemptyCells()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="number"></param>
        /// <returns>
        ///   The method returns a set consisting of name plus the names of all 
        ///   other cells whose value depends, directly or indirectly, on the 
        ///   named cell.
        /// 
        ///   <para>
        ///     For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
        ///     set {A1, B1, C1} is returned.
        ///   </para>
        /// </returns>
        public override ISet<string> SetCellContents(string name, double number)
        {
            cells[name].contents = number;
            return GetAllDependees(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public override ISet<string> SetCellContents(string name, string text)
        {
            cells[name].contents = text;
            return GetAllDependees(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="formula"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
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
        }
        
    }

    /// <summary>
    /// An object that contains the name and the contents of a single cell in a spreadsheet.
    /// </summary>
    internal class Cell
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
