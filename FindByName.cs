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
            dataGridView2.Rows.Clear();

            Node[] foundBooks = _list.FindAll(titleBox.Text);

            if (foundBooks.Length > 0)
            {
                int position = 1;
                for (int i = 0; i < foundBooks.Length; i++)
                {
                    dataGridView2.Rows.Add(
                        position,
                        foundBooks[i].Id,
                        foundBooks[i].Title,
                        foundBooks[i].Author,
                        foundBooks[i].Year
                    );
                    position++;
                }
                dataGridView2.Visible = true;
            }
            else
            {
                MessageBox.Show("Книги не найдены!");
            }

        }
    }
}
