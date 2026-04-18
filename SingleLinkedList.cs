using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Laba_2_SingleLinkedList_Part1
{
    public class Node
    {

        private int _id;
        private string _title;
        private string _author;
        private int _year;
        private Node _link;

        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }


        public Node Link
        {
            get { return _link; }
            set { _link = value; }

        }

        public Node() { }

        public Node(int id, string title, string author, int year, Node link)
        {
            Id = id;
            Title = title;
            Author = author;
            Year = year;
            Link = link;
        }

        public Node(int id, string title, string author, int year)
        {
            Id = id;
            Title = title;
            Author = author;
            Year = year;
        }
    }
    public class SingleLinkedList
    {
        private Node first;

        public Node First { get { return first; } set { first = value; } }

        public SingleLinkedList()
        {
            first = null;
        }

        public void DestroyList()
        {
            first = null;
        }

        public void InsertBeforeFirst(int id, string title, string author, int year)
        {
            Node p = new Node(id, title, author, year);
            if (first == null) first = p;
            else
            {
                p.Link = first;
                first = p;
            }

        }

        public void InsertInEnd(int id, string title, string author, int year)
        {
            Node p = new Node(id, title, author, year);

            if (first == null) first = p;

            else
            {
                Node q = first;
                while (q.Link != null) q = q.Link;
                q.Link = p;
            }
        }

        public void InsertInAny(int id, string title, string author, int year, int n)
        {

            if (n == 1)
            {
                Node p = new Node(id, title, author, year);
                if (first == null) first = p;
                else
                {
                    p.Link = first;
                    first = p;
                }
            }

            else
            {
                Node p = new Node(id, title, author, year);
                Node q = first;

                if (first == null)
                {
                    MessageBox.Show($"Невозможно вставить в позицию {n}, список пуст");
                }
                else
                {
                    int currentIndex = 1;

                    while (q != null && currentIndex < n - 1)
                    {
                        q = q.Link;
                        currentIndex++;
                    }

                    if (q != null)
                    {
                        p.Link = q.Link;
                        q.Link = p;
                    }
                    else MessageBox.Show("Индекс выходит за пределы списка, вставка невозможна");
                }

            }
        }

        public void Create2(int[] id, string[] title, string[] author, int[] year)
        {
            Node p;
            Node last;

            int arrLengths = id.Length;

            if (id.Length == 0 || title.Length == 0 || author.Length == 0 || year.Length == 0)
                throw new Exception("Массивы не должны быть пустыми");

            if (id.Length != arrLengths || title.Length != arrLengths ||
                author.Length != arrLengths || year.Length != arrLengths)
                throw new Exception("Массивы должны быть одной длины");

            first = new Node(id[0], title[0], author[0], year[0]);
            last = first;

            for (int i = 1; i < arrLengths; i++)
            {
                p = new Node(id[i], title[i], author[i], year[i]);
                last.Link = p;
                last = p;
            }

        }

        public void DeleteFirst()
        {
            if (first != null) first = first.Link;

        }

        public void DeleteLast()
        {
            if (first == null)
            {
                MessageBox.Show("Список пустой");
            }
            else if (first.Link == null) first = null;

            else
            {
                Node p = first;

                while (p.Link.Link != null) p = p.Link;
                p.Link = null;
            }
        }

        public void DeleteAt(int n)
        {
            if (first == null)
            {
                MessageBox.Show("Список пуст");
            }
            else if (n == 1)
            {
                first = first.Link;
            }
            else if (n > 1)
            {
                int index = 1;
                Node p = first;

                while (p != null && index < n - 1)
                {
                    p = p.Link;
                    index++;
                }

                if (p == null || p.Link == null)
                {
                    MessageBox.Show("Длина списка меньше указанного индекса");
                }
                else
                {
                    p.Link = p.Link.Link;
                }
            }
            else
            {
                MessageBox.Show("Неправильный индекс");
            }
        }
        public void DeleteCurrent(ref Node p)
        {
            if (p != null)
            {
                if (p == first) first = first.Link;

                else
                {
                    Node q = first;

                    while (q.Link != p)
                    {
                        q = q.Link;
                    }

                    q.Link = p.Link;

                    p = null;
                }
            }
        }
        public void AddNewBook(int id, string title, string author, int year)
        {
            Node p = new Node(id, title, author, year);

            if (first == null)
            {
                first = p;
            }
            else
            {
                Node q = first;

                while (q.Link != null) q = q.Link;

                q.Link = p;
            }

        }

        public void DeleteByYear(int year)
        {
            if (first != null)
            {
                Node p = first;

                while (p != null)
                {
                    if (p.Year < year)
                    {
                        Node q = p;
                        p = p.Link;
                        DeleteCurrent(ref q);
                    }
                    else { p = p.Link; }
                }
            }
        }

        public Node[] FindAll(string title)
        {
            Node[] nodes = new Node[0];
            Node p = first;

            while (p != null)
            {
                if (p.Title == title)
                {
                    Node[] newArr = new Node[nodes.Length + 1];

                    for (int i = 0; i < nodes.Length; i++)
                    {
                        newArr[i] = nodes[i];
                    }

                    newArr[nodes.Length] = p;

                    nodes = newArr;
                }
                p = p.Link;
            }

            return nodes;
        }
        public void Print()
        {
            Node p = first;

            while (p != null)
            {
                MessageBox.Show($"Инвентарный номер - {p.Id}, название - {p.Title}," +
                    $" автор - {p.Author}, год выпуска - {p.Year}");
                p = p.Link;
            }
        }

        public void FillDataGridView(DataGridView dgv)
        {
            dgv.Rows.Clear();

            if (dgv.Columns.Count == 0)
            {
                dgv.Columns.Add("Position", "№ п/п");
                dgv.Columns.Add("Id", "Инв. номер");
                dgv.Columns.Add("Title", "Название");
                dgv.Columns.Add("Author", "Автор");
                dgv.Columns.Add("Year", "Год");

                dgv.Columns["Position"].Width = 50;
                dgv.Columns["Id"].Width = 100;
                dgv.Columns["Title"].Width = 200;
                dgv.Columns["Author"].Width = 150;
                dgv.Columns["Year"].Width = 80;
            }

            Node current = first;
            int position = 1;

            while (current != null)
            {
                dgv.Rows.Add(
                    position,
                    current.Id,
                    current.Title,
                    current.Author,
                    current.Year
                );
                current = current.Link;
                position++;
            }
        }
    }
}


