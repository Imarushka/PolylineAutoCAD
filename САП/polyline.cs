using System;
using System.Windows.Forms;
using Autodesk.AutoCAD.ApplicationServices;
using acad = Autodesk.AutoCAD.ApplicationServices.Application;
using System.IO;
using System.Drawing;

namespace САП
{
    public partial class polyline : Form
    {
        public static string ValueX, ValueY, sizeP, path = null, converter;
        public static bool isol = false, smooth = false;
        public static StreamReader sr;
        public static byte r,g,b;
        public polyline()
        {
            InitializeComponent();
        }
        private void polyline_Load(object sender, EventArgs e)
        {
      
        }

        private void OK_Click(object sender, EventArgs e)
        {
            Document Doc = acad.DocumentManager.MdiActiveDocument;
            try
            {
                ValueX = Xtext.Text;
                ValueY = Ytext.Text;
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите координаты начала полилинии", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                sizeP = Size1.Text;
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите размер полилинии", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (path != null)
            {
                sr = new StreamReader(path);
            }
            else { 
                MessageBox.Show("Откройте файл с координатами полилинии", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Isolation.Checked)
            {
                isol = true;
            }
            if (Smoothing.Checked)
            {
                smooth = true;
            }

            Doc.SendStringToExecute("Polyline ", true, false, true);

            return;
        }
        private void Cancel_Click(object sender, EventArgs e)
        {
            polyline.formInstance.Hide();
        }

        private void MouseIndicate_Click(object sender, EventArgs e)
        {
            formInstance.Hide();
            var Doc = acad.DocumentManager.MdiActiveDocument;
            var pr = Doc.Editor.GetPoint("\\Выберите точку: ");

            Xtext.Text = Convert.ToString(pr.Value.X);
            Ytext.Text = Convert.ToString(pr.Value.Y);
            formInstance.Show();
        }

        private void OpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog Fd = new OpenFileDialog();
            Fd.Title = "Выберите файл";
            Fd.InitialDirectory = @"D:\";
            Fd.Filter = "Текстовые файлы (*.txt *.rtf)|*.txt;*.rtf|Все файлы|*.*";
            if(Fd.ShowDialog() == DialogResult.OK)
                path = Fd.FileName;
        }

        private void Colour_Click(object sender, EventArgs e)
        {
            ColorDialog MyDialog = new ColorDialog();
            MyDialog.AllowFullOpen = true;
            MyDialog.ShowHelp = true;
            MyDialog.Color = textBox1.ForeColor;
            if (MyDialog.ShowDialog() == DialogResult.OK)
            {
                r = MyDialog.Color.R;
                g = MyDialog.Color.G;
                b = MyDialog.Color.B;
                textBox1.BackColor = MyDialog.Color;
            }
        }

        private void Smoothing_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void Isolation_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void Size_TextChanged(object sender, EventArgs e)
        {
            
        }
        private void X_TextChanged(object sender, EventArgs e)
        {

        }
        private void Y_TextChanged(object sender, EventArgs e)
        {

        }
        private void Thickness_Click(object sender, EventArgs e)
        {

        }
        private void ColourImage(object sender, EventArgs e)
        {

        }
        private void InsertPoint_Enter(object sender, EventArgs e)
        {

        }
    }
}
