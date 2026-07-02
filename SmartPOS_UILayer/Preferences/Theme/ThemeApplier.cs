using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Preferences.Theme
{
    public class ThemeApplier:IPreferenceApplier
    {
        private static ThemeStyle Theme => ThemeManager.Current;

        private readonly Dictionary<Type, Action<Control>> _handlers;

        public ThemeApplier()
        {
            _handlers = new()
        {
            { typeof(Form), c => ApplyForm((Form)c) },
            { typeof(Label), c => ApplyLabel((Label)c) },
            { typeof(Button), c => ApplyButton((Button)c) },
            { typeof(TextBox), c => ApplyTextBox((TextBox)c) },
            { typeof(CheckBox), c => ApplyCheckBox((CheckBox)c) },
            { typeof(RadioButton), c => ApplyRadioButton((RadioButton)c) },
            { typeof(GroupBox), c => ApplyGroupBox((GroupBox)c) },
            { typeof(Panel), c => ApplyPanel((Panel)c) },
            { typeof(DataGridView), c => ApplyGrid((DataGridView)c) }
        };
        }

        public void Apply(Control control)
        {
            foreach (var handler in _handlers)
            {
                if (handler.Key.IsAssignableFrom(control.GetType()))
                {
                    handler.Value(control);
                    return;
                }
            }
        }

        private static Font DefaultFont =>
            new(
                Theme.FontFamily,
                Theme.DefaultFontSize,
                Theme.DefaultFontStyle);

        private static Font HeaderFont =>
            new(
                Theme.FontFamily,
                Theme.HeaderFontSize,
                Theme.HeaderFontStyle);

        #region Apply Methods

        private static void ApplyForm(Form form)
        {
            form.BackColor = Theme.WindowBackground;
            form.ForeColor = Theme.PrimaryText;
            form.Font = DefaultFont;
        }

        private static void ApplyPanel(Panel panel)
        {
            panel.BackColor = Theme.SurfaceBackground;
            panel.ForeColor = Theme.PrimaryText;
        }

        private static void ApplyGroupBox(GroupBox group)
        {
            group.BackColor = Theme.SurfaceBackground;
            group.ForeColor = Theme.PrimaryText;
            group.Font = HeaderFont;
        }

        private static void ApplyLabel(Label label)
        {
            label.ForeColor = Theme.PrimaryText;
            label.Font = DefaultFont;
        }

        private static void ApplyButton(Button button)
        {
            button.BackColor = Theme.PrimaryColor;
            button.ForeColor = Color.White;
            button.Font = DefaultFont;
        }

        private static void ApplyTextBox(TextBox textBox)
        {
            textBox.BackColor = Theme.InputBackground;
            textBox.ForeColor = Theme.InputText;
            textBox.Font = DefaultFont;
        }

        private static void ApplyCheckBox(CheckBox checkBox)
        {
            checkBox.ForeColor = Theme.PrimaryText;
            checkBox.Font = DefaultFont;
        }

        private static void ApplyRadioButton(RadioButton radioButton)
        {
            radioButton.ForeColor = Theme.PrimaryText;
            radioButton.Font = DefaultFont;
        }

        private static void ApplyGrid(DataGridView grid)
        {
            grid.BackgroundColor = Theme.GridBackground;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.GridHeaderBackground;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.GridHeaderText;

            grid.DefaultCellStyle.BackColor = Theme.GridRowBackground;
            grid.DefaultCellStyle.ForeColor = Theme.PrimaryText;

            grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.GridAlternateRowBackground;

            grid.DefaultCellStyle.SelectionBackColor = Theme.GridSelectedRow;
            grid.DefaultCellStyle.SelectionForeColor = Theme.GridSelectedText;

            grid.GridColor = Theme.GridLines;

            grid.Font = DefaultFont;
        }

        #endregion
    }
}
