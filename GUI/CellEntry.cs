using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GUI.MainPage;

namespace GUI
{
    public class CellEntry : Entry
    {

        private ActionOnCompleted onChange;

        public CellEntry(char column, int row, ActionOnCompleted changeAction) : base()
        {
            this.StyleId = $"{column}{row}";
            this.Completed += CellChangedValue;
            onChange = changeAction;
        }

        public void ClearAndUnfocus()
        {
            this.Unfocus();
            this.Text = "";
        }

        private void CellChangedValue(object sender, EventArgs e)
        {
            Unfocus();
            onChange('A', Convert.ToInt32(this.StyleId));
        }
    }
}
