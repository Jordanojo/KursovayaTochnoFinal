namespace KursovayaTochnoFinal
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PanelContent = new Panel();
            listBox1 = new ListBox();
            checkBox3 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            radioButton4 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            PanelKnopki = new Panel();
            Sozdat = new Button();
            Vihod = new Button();
            Vpered = new Button();
            Nazad = new Button();
            label1 = new Label();
            Shag = new Label();
            Podskazka = new Label();
            PanelContent.SuspendLayout();
            PanelKnopki.SuspendLayout();
            SuspendLayout();
            // 
            // PanelContent
            // 
            PanelContent.Controls.Add(listBox1);
            PanelContent.Controls.Add(checkBox3);
            PanelContent.Controls.Add(checkBox2);
            PanelContent.Controls.Add(checkBox1);
            PanelContent.Controls.Add(radioButton4);
            PanelContent.Controls.Add(radioButton3);
            PanelContent.Controls.Add(radioButton2);
            PanelContent.Controls.Add(radioButton1);
            PanelContent.Location = new Point(86, 92);
            PanelContent.Name = "PanelContent";
            PanelContent.Size = new Size(788, 289);
            PanelContent.TabIndex = 0;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(516, 48);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(228, 214);
            listBox1.TabIndex = 7;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(296, 190);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(61, 19);
            checkBox3.TabIndex = 6;
            checkBox3.Text = "\tХмель";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(296, 120);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(54, 19);
            checkBox2.TabIndex = 5;
            checkBox2.Text = "Мята";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(296, 49);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(49, 19);
            checkBox1.TabIndex = 4;
            checkBox1.Text = "Мёд";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(61, 218);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(80, 19);
            radioButton4.TabIndex = 3;
            radioButton4.TabStop = true;
            radioButton4.Text = "Бочка 50л";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(61, 164);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(95, 19);
            radioButton3.TabIndex = 2;
            radioButton3.TabStop = true;
            radioButton3.Text = "Бочонок 10л";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(61, 106);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(66, 19);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "2 литра";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(61, 48);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(73, 19);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "5 литров";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // PanelKnopki
            // 
            PanelKnopki.Controls.Add(Sozdat);
            PanelKnopki.Controls.Add(Vihod);
            PanelKnopki.Controls.Add(Vpered);
            PanelKnopki.Controls.Add(Nazad);
            PanelKnopki.Location = new Point(86, 404);
            PanelKnopki.Name = "PanelKnopki";
            PanelKnopki.Size = new Size(464, 63);
            PanelKnopki.TabIndex = 1;
            // 
            // Sozdat
            // 
            Sozdat.Location = new Point(356, 27);
            Sozdat.Name = "Sozdat";
            Sozdat.Size = new Size(75, 23);
            Sozdat.TabIndex = 3;
            Sozdat.Text = "СОЗДАТЬ";
            Sozdat.UseVisualStyleBackColor = true;
            Sozdat.Click += Sozdat_Click;
            // 
            // Vihod
            // 
            Vihod.Location = new Point(251, 27);
            Vihod.Name = "Vihod";
            Vihod.Size = new Size(75, 23);
            Vihod.TabIndex = 2;
            Vihod.Text = "Выход";
            Vihod.UseVisualStyleBackColor = true;
            Vihod.Click += Vihod_Click;
            // 
            // Vpered
            // 
            Vpered.Location = new Point(140, 27);
            Vpered.Name = "Vpered";
            Vpered.Size = new Size(75, 23);
            Vpered.TabIndex = 1;
            Vpered.Text = "Вперёд";
            Vpered.UseVisualStyleBackColor = true;
            Vpered.Click += Vpered_Click;
            // 
            // Nazad
            // 
            Nazad.Location = new Point(26, 27);
            Nazad.Name = "Nazad";
            Nazad.Size = new Size(75, 23);
            Nazad.TabIndex = 0;
            Nazad.Text = "Назад";
            Nazad.UseVisualStyleBackColor = true;
            Nazad.Click += Nazad_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(112, 10);
            label1.Name = "label1";
            label1.Size = new Size(145, 30);
            label1.TabIndex = 2;
            label1.Text = "КВАСОВАРНЯ";
            // 
            // Shag
            // 
            Shag.AutoSize = true;
            Shag.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Shag.Location = new Point(147, 53);
            Shag.Name = "Shag";
            Shag.Size = new Size(47, 25);
            Shag.TabIndex = 3;
            Shag.Text = "Шаг";
            // 
            // Podskazka
            // 
            Podskazka.AutoSize = true;
            Podskazka.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Podskazka.Location = new Point(86, 512);
            Podskazka.Name = "Podskazka";
            Podskazka.Size = new Size(112, 30);
            Podskazka.TabIndex = 4;
            Podskazka.Text = "Подсказка";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 594);
            Controls.Add(Podskazka);
            Controls.Add(Shag);
            Controls.Add(label1);
            Controls.Add(PanelKnopki);
            Controls.Add(PanelContent);
            Name = "Form1";
            Text = "Form1";
            PanelContent.ResumeLayout(false);
            PanelContent.PerformLayout();
            PanelKnopki.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel PanelContent;
        private RadioButton radioButton1;
        private Panel PanelKnopki;
        private Label label1;
        private Label Shag;
        private Label Podskazka;
        private RadioButton radioButton4;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private ListBox listBox1;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private Button Sozdat;
        private Button Vihod;
        private Button Vpered;
        private Button Nazad;
    }
}
