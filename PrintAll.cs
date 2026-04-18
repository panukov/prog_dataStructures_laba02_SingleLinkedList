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
    public partial class PrintAll : Form
    {
        SingleLinkedList _list;
        public PrintAll(SingleLinkedList list)
        {
            InitializeComponent();
            _list = list;
            _list.FillDataGridView(dataGridView1);
        }
    }
}
