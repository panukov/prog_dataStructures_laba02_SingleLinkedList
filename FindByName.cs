using Laba_2_SingleLinkedList_Part1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Laba_2_SingleLinkedList1
{
    public partial class FindByName : Form
    {
        SingleLinkedList _list;
        public FindByName(SingleLinkedList list)
        {
            InitializeComponent();
            _list = list;
            _list.FillDataGridView(dataGridView1);
            _list.FillDataGridView(dataGridView2);
            dataGridView2.Visible = false;
        }

        private void FindBtn_Click(object sender, EventArgs e)
        {
            SingleLinkedList foundBooks = _list.FindAll(titleBox.Text);

            if (foundBooks.First != null)
            {
                dataGridView2.Rows.Clear();
                foundBooks.FillDataGridView(dataGridView2);
                dataGridView2.Visible = true;
            }
            
            else
            {
                MessageBox.Show("Книги не найдены!");
            }

        }
    }
}
