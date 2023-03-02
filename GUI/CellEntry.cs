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

        private ActionOnFocused onFocus;

        public CellEntry(char column, int row, ActionOnCompleted changeAction, ActionOnFocused focus) : base()
        {
            this.StyleId = $"{column}{row}";
            this.Completed += CellChangedValue;
            this.Focused += CellFocused;
            onChange = changeAction;
            onFocus = focus;
        }

        private void CellChangedValue(object sender, EventArgs e)
        {
            onChange(this.StyleId[0], int.Parse(this.StyleId[1..]), this.Text);
        }

        private void CellFocused(object sender, EventArgs e)
        {
            onFocus(this.StyleId[0], int.Parse(this.StyleId[1..]), this.Text);
        }
    }
}
