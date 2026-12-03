using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Logistica.UI
{
    // Utilidades para construir controles por codigo (sin archivos .Designer.cs).
    internal static class UIHelper
    {
        public static GroupBox Grupo(Control padre, string titulo, int x, int y, int w, int h)
        {
            GroupBox g = new GroupBox { Text = titulo, Location = new Point(x, y), Size = new Size(w, h) };
            padre.Controls.Add(g);
            return g;
        }

        public static Label Etiqueta(Control padre, string texto, int x, int y, int w = 90)
        {
            Label l = new Label { Text = texto, Location = new Point(x, y + 3), Size = new Size(w, 20) };
            padre.Controls.Add(l);
            return l;
        }

        public static Button Boton(Control padre, string texto, int x, int y, int w, int h = 30)
        {
            Button b = new Button { Text = texto, Location = new Point(x, y), Size = new Size(w, h) };
            padre.Controls.Add(b);
            return b;
        }

        public static ComboBox Combo(Control padre, int x, int y, int w)
        {
            ComboBox c = new ComboBox { Location = new Point(x, y), Width = w, DropDownStyle = ComboBoxStyle.DropDownList };
            padre.Controls.Add(c);
            return c;
        }

        public static TextBox Texto(Control padre, int x, int y, int w)
        {
            TextBox t = new TextBox { Location = new Point(x, y), Width = w };
            padre.Controls.Add(t);
            return t;
        }

        public static NumericUpDown Numero(Control padre, int x, int y, int w, decimal min, decimal max, decimal valor, int decimales = 0)
        {
            NumericUpDown n = new NumericUpDown
            {
                Location = new Point(x, y), Width = w, Minimum = min, Maximum = max,
                DecimalPlaces = decimales, Value = valor
            };
            padre.Controls.Add(n);
            return n;
        }

        public static ListView Lista(string[] columnas, int[] anchos)
        {
            ListView lv = new ListView { View = View.Details, FullRowSelect = true, GridLines = true, Dock = DockStyle.Fill };
            for (int i = 0; i < columnas.Length; i++) lv.Columns.Add(columnas[i], anchos[i]);
            return lv;
        }

        public static TextBox Consola()
        {
            return new TextBox
            {
                Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false,
                Font = new Font("Consolas", 9f), BackColor = Color.White, Dock = DockStyle.Fill
            };
        }

        // La consola usa "\n"; los TextBox de Windows necesitan "\r\n".
        public static string ParaTextBox(string s)
        {
            return s.Replace("\r\n", "\n").Replace("\n", "\r\n");
        }

        // Ejecuta una accion que imprime con Console.WriteLine y devuelve lo impreso como texto.
        public static string Capturar(Action accion)
        {
            TextWriter anterior = Console.Out;
            StringWriter sw = new StringWriter();
            Console.SetOut(sw);
            try { accion(); }
            finally { Console.SetOut(anterior); }
            return ParaTextBox(sw.ToString());
        }
    }
}
