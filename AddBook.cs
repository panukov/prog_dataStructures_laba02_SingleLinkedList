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
    public partial class AddBook : Form
    {
        SingleLinkedList _list;
        public AddBook(SingleLinkedList list)
        {
            InitializeComponent();
            _list = list;
        }
    }
}
