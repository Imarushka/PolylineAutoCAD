using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Windows.Forms;
using acad = Autodesk.AutoCAD.ApplicationServices.Application;
using Autodesk.AutoCAD.EditorInput;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.Internal;
using Autodesk.AutoCAD.DatabaseServices;

namespace САП
{
    partial class polyline
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        static public САП.polyline formInstance;
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Smoothing = new System.Windows.Forms.CheckBox();
            this.Colour = new System.Windows.Forms.Button();
            this.Isolation = new System.Windows.Forms.CheckBox();
            this.OpenFile = new System.Windows.Forms.Button();
            this.Cancel = new System.Windows.Forms.Button();
            this.OK = new System.Windows.Forms.Button();
            this.MouseIndicate = new System.Windows.Forms.Button();
            this.Size1 = new System.Windows.Forms.TextBox();
            this.Thickness = new System.Windows.Forms.Label();
            this.Xtext = new System.Windows.Forms.TextBox();
            this.Ytext = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.InsertPoint = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.InsertPoint.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Smoothing
            // 
            this.Smoothing.AutoSize = true;
            this.Smoothing.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Smoothing.Location = new System.Drawing.Point(16, 64);
            this.Smoothing.Name = "Smoothing";
            this.Smoothing.Size = new System.Drawing.Size(94, 17);
            this.Smoothing.TabIndex = 0;
            this.Smoothing.Text = "Сглаживание";
            this.Smoothing.UseVisualStyleBackColor = true;
            this.Smoothing.CheckedChanged += new System.EventHandler(this.Smoothing_CheckedChanged);
            // 
            // Colour
            // 
            this.Colour.BackColor = System.Drawing.Color.Silver;
            this.Colour.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Colour.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.Colour.Location = new System.Drawing.Point(16, 19);
            this.Colour.Name = "Colour";
            this.Colour.Size = new System.Drawing.Size(127, 31);
            this.Colour.TabIndex = 1;
            this.Colour.Text = "Цвет";
            this.Colour.UseVisualStyleBackColor = false;
            this.Colour.Click += new System.EventHandler(this.Colour_Click);
            // 
            // Isolation
            // 
            this.Isolation.AutoSize = true;
            this.Isolation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Isolation.Location = new System.Drawing.Point(16, 93);
            this.Isolation.Name = "Isolation";
            this.Isolation.Size = new System.Drawing.Size(75, 17);
            this.Isolation.TabIndex = 2;
            this.Isolation.Text = "Замкнуть";
            this.Isolation.UseVisualStyleBackColor = true;
            this.Isolation.CheckedChanged += new System.EventHandler(this.Isolation_CheckedChanged);
            // 
            // OpenFile
            // 
            this.OpenFile.BackColor = System.Drawing.Color.Silver;
            this.OpenFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.OpenFile.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.OpenFile.Location = new System.Drawing.Point(28, 181);
            this.OpenFile.Name = "OpenFile";
            this.OpenFile.Size = new System.Drawing.Size(166, 24);
            this.OpenFile.TabIndex = 3;
            this.OpenFile.Text = "Открыть файл";
            this.OpenFile.UseVisualStyleBackColor = false;
            this.OpenFile.Click += new System.EventHandler(this.OpenFile_Click);
            // 
            // Cancel
            // 
            this.Cancel.BackColor = System.Drawing.Color.Silver;
            this.Cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Cancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.Cancel.Location = new System.Drawing.Point(358, 181);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(85, 24);
            this.Cancel.TabIndex = 4;
            this.Cancel.Text = "Cancel";
            this.Cancel.UseVisualStyleBackColor = false;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // OK
            // 
            this.OK.BackColor = System.Drawing.Color.Silver;
            this.OK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.OK.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.OK.Location = new System.Drawing.Point(243, 181);
            this.OK.Name = "OK";
            this.OK.Size = new System.Drawing.Size(85, 24);
            this.OK.TabIndex = 5;
            this.OK.Text = "OK";
            this.OK.UseVisualStyleBackColor = false;
            this.OK.Click += new System.EventHandler(this.OK_Click);
            // 
            // MouseIndicate
            // 
            this.MouseIndicate.BackColor = System.Drawing.Color.Silver;
            this.MouseIndicate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MouseIndicate.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.MouseIndicate.Location = new System.Drawing.Point(6, 113);
            this.MouseIndicate.Name = "MouseIndicate";
            this.MouseIndicate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.MouseIndicate.Size = new System.Drawing.Size(200, 29);
            this.MouseIndicate.TabIndex = 6;
            this.MouseIndicate.Text = "Указать мышью -->";
            this.MouseIndicate.UseVisualStyleBackColor = false;
            this.MouseIndicate.Click += new System.EventHandler(this.MouseIndicate_Click);
            // 
            // Size1
            // 
            this.Size1.Location = new System.Drawing.Point(101, 124);
            this.Size1.Name = "Size1";
            this.Size1.Size = new System.Drawing.Size(81, 20);
            this.Size1.TabIndex = 9;
            this.Size1.TextChanged += new System.EventHandler(this.Size_TextChanged);
            // 
            // Thickness
            // 
            this.Thickness.AutoSize = true;
            this.Thickness.Location = new System.Drawing.Point(13, 127);
            this.Thickness.Name = "Thickness";
            this.Thickness.Size = new System.Drawing.Size(53, 13);
            this.Thickness.TabIndex = 10;
            this.Thickness.Text = "Толщина";
            this.Thickness.Click += new System.EventHandler(this.Thickness_Click);
            // 
            // Xtext
            // 
            this.Xtext.Location = new System.Drawing.Point(125, 29);
            this.Xtext.Name = "Xtext";
            this.Xtext.Size = new System.Drawing.Size(81, 20);
            this.Xtext.TabIndex = 11;
            this.Xtext.TextChanged += new System.EventHandler(this.X_TextChanged);
            // 
            // Ytext
            // 
            this.Ytext.Location = new System.Drawing.Point(125, 65);
            this.Ytext.Name = "Ytext";
            this.Ytext.Size = new System.Drawing.Size(81, 20);
            this.Ytext.TabIndex = 12;
            this.Ytext.TextChanged += new System.EventHandler(this.Y_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Координата X:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 68);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Координата Y:";
            // 
            // InsertPoint
            // 
            this.InsertPoint.Controls.Add(this.label4);
            this.InsertPoint.Controls.Add(this.MouseIndicate);
            this.InsertPoint.Controls.Add(this.label3);
            this.InsertPoint.Controls.Add(this.Xtext);
            this.InsertPoint.Controls.Add(this.Ytext);
            this.InsertPoint.Location = new System.Drawing.Point(237, 12);
            this.InsertPoint.Name = "InsertPoint";
            this.InsertPoint.Size = new System.Drawing.Size(214, 163);
            this.InsertPoint.TabIndex = 15;
            this.InsertPoint.TabStop = false;
            this.InsertPoint.Text = "Точка вставки";
            this.InsertPoint.Enter += new System.EventHandler(this.InsertPoint_Enter);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.Size1);
            this.groupBox1.Controls.Add(this.Smoothing);
            this.groupBox1.Controls.Add(this.Thickness);
            this.groupBox1.Controls.Add(this.Isolation);
            this.groupBox1.Controls.Add(this.Colour);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 163);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Параметры полилинии";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.SlateGray;
            this.textBox1.Location = new System.Drawing.Point(149, 19);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(33, 33);
            this.textBox1.TabIndex = 17;
            this.textBox1.TextChanged += new System.EventHandler(this.ColourImage);
            this.textBox1.VisibleChanged += new System.EventHandler(this.polyline_Load);
            // 
            // polyline
            // 
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(460, 221);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.InsertPoint);
            this.Controls.Add(this.OK);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.OpenFile);
            this.Name = "polyline";
            this.Text = "Полилиния";
            this.Load += new System.EventHandler(this.polyline_Load);
            this.InsertPoint.ResumeLayout(false);
            this.InsertPoint.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.CheckBox Smoothing;
        private System.Windows.Forms.Button Colour;
        private System.Windows.Forms.CheckBox Isolation;
        private System.Windows.Forms.Button OpenFile;
        public System.Windows.Forms.Button Cancel;
        public System.Windows.Forms.Button OK;
        private System.Windows.Forms.Button MouseIndicate;
        private System.Windows.Forms.TextBox Size1;
        private System.Windows.Forms.Label Thickness;
        private System.Windows.Forms.TextBox Xtext;
        private System.Windows.Forms.TextBox Ytext;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox InsertPoint;
        private System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.TextBox textBox1;
    }

    public class Command : IExtensionApplication
    {
        public void Initialize()
        {
            acad.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\nEnter \"ShowPoly\" to bring up the application...\n" + Environment.NewLine);
            polyline.formInstance = new polyline();
            polyline.formInstance.Show();
        }
        public void Terminate()
        {
            MessageBox.Show("Функция отключена");
        }
        private void HideForm()
        {
            polyline.formInstance.Hide();
        }
        private void ShowForm()
        {
            polyline.formInstance.Show();
        }

        [CommandMethod("Polyline ")]
        public void CommandPoly()
        {
            HideForm();
            Document doc = acad.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            List<string> polyL = new List<string>();

            ed.Command("-цвет", "п", polyline.r + "," + polyline.g + "," + polyline.b);
            polyL.Add("_pline");
            polyL.Add(polyline.ValueX + "," + polyline.ValueY);
            polyL.Add("_width");
            polyL.Add(polyline.sizeP);
            polyL.Add(polyline.sizeP);

            polyline.converter = polyline.sr.ReadToEnd();
            polyline.converter = polyline.converter.Replace("\r\n", " ");
            polyline.converter = polyline.converter.Replace(",", " ");
            string[] split = polyline.converter.Split(' ');
            split = split.Where(x => x != "").ToArray();

            int i = 0;
            while (i < split.Length)
            {
                if (split[i] != "_a" && split[i] != "_A" && split[i] != "_l" && split[i] != "_L")
                {
                polyline.ValueX = split[i++];
                polyline.ValueY = split[i++];
                polyL.Add(polyline.ValueX + ',' + polyline.ValueY);
                }
                else if(split[i] != "_l" && split[i] != "_L")
                {
                    i++;
                    polyL.Add("_a");
                }
                else {
                    i++;
                    polyL.Add("_l");
                }
            }
            polyL.Add("");
            ed.Command(polyL.ToArray());

            ObjectId id = Utils.EntLast();

            if (polyline.isol)
            {
               ed.Command("_pedit" ,id,"_c", "");
               polyline.isol = false;
            }

            if (polyline.smooth)
            {
                ed.Command("_pedit", id,"_s", "");
                polyline.smooth = false;
            }

            ShowForm();
            return;
        }
        [CommandMethod("ShowPoly")]
        public void CommandDialog()
        {
            ShowForm();
        }
    }
}