using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MCProtocol_Connection.FormUltility
{
    internal class dgvUlt
    {
        private DataGridView dgv;
        private ContextMenuStrip cms;

        public dgvUlt(DataGridView gridView, ContextMenuStrip contextMenu, bool columnAutosize = true)
        {
            dgv = gridView;
            cms = contextMenu;
            // Setup DataGridView for Excel-like behavior
            dgv.AllowUserToAddRows = false;   // no * row at bottom
            dgv.AllowUserToDeleteRows = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = true;

            // Attach RowPostPaint event for numbering
            dgv.RowPostPaint += Dgv_RowPostPaint;

            dgv.ContextMenuStrip = cms;
            if(columnAutosize)
            {
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }
        public dgvUlt(DataGridView gridView, bool columnAutosize = true)
        {
            dgv = gridView;
            // Setup DataGridView for Excel-like behavior
            dgv.AllowUserToAddRows = false;   // no * row at bottom
            dgv.AllowUserToDeleteRows = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = true;

            // Attach RowPostPaint event for numbering
            dgv.RowPostPaint += Dgv_RowPostPaint;
            if (columnAutosize)
            {
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
        }

        public void AddRow(params object[] values)
        {
            dgv.Rows.Add(values);
        }

        public void AddRowHeader(params string[] addingHeaders)
        {
            while (dgv.Rows.Count < addingHeaders.Length)
            {
                dgv.Rows.Add();
            }
            for (int i = 0; i< addingHeaders.Length; i++) 
            {
                dgv.Rows[i].HeaderCell.Value = addingHeaders[i];
            }
            
        }

        public void DeleteSelectedRows()
        {
            foreach (DataGridViewRow row in dgv.SelectedRows)
            {
                if (!row.IsNewRow) dgv.Rows.Remove(row);
            }
        }

        public List<object> readRowData()
        {
            List<object> data = new List<object>();
            foreach (DataGridViewRow row in dgv.SelectedRows)
            { 
                for (int i = 0; i < dgv.ColumnCount; i++)
                {
                    data.Add(row.Cells[i].Value);
                }
            }
            return data;
        }

        public void UpdateRowValue(string device, string address, string columnName, object newValue)
        {
            foreach (DataGridViewRow row in dgv.SelectedRows)
            {
                if (row.Cells[0].Value.ToString() == device &&
                    row.Cells[1].Value.ToString() == address)
                {
                    row.Cells[columnName].Value = newValue; // write value into "Value" column
                    break;
                }
            }
        }

        public void DisableEditting(int cols)
        {
            dgv.Columns[cols].ReadOnly = true;
        }
        private void Dgv_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string rowNumber = (e.RowIndex + 1).ToString();

            using (SolidBrush brush = new SolidBrush(dgv.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString(
                    rowNumber,
                    e.InheritedRowStyle.Font,
                    brush,
                    e.RowBounds.Location.X + 15,
                    e.RowBounds.Location.Y + 4
                );
            }
        }
    }
}
