namespace ClientProgram1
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
            button1 = new Button();
            richTextBox1 = new RichTextBox();
            Set = new Button();
            richTextBox2 = new RichTextBox();
            button2 = new Button();
            comboBox1 = new ComboBox();
            checkBox1 = new CheckBox();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Location = new Point(520, 216);
            button1.Name = "button1";
            button1.Size = new Size(94, 223);
            button1.TabIndex = 0;
            button1.Text = "Send\r\n";
            button1.UseVisualStyleBackColor = true;
            button1.Click += send_button_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Enabled = false;
            richTextBox1.Location = new Point(7, 216);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(507, 223);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // Set
            // 
            Set.Location = new Point(520, 37);
            Set.Name = "Set";
            Set.Size = new Size(94, 121);
            Set.TabIndex = 2;
            Set.Text = "Connect";
            Set.UseVisualStyleBackColor = true;
            Set.Click += Set_Click;
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(3, 38);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(511, 120);
            richTextBox2.TabIndex = 3;
            richTextBox2.Text = "";
            // 
            // button2
            // 
            button2.Location = new Point(620, 37);
            button2.Name = "button2";
            button2.Size = new Size(156, 121);
            button2.TabIndex = 4;
            button2.Text = "Disconnect";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Simon ", "Duco ", "Richi ", "Santi " });
            comboBox1.Location = new Point(817, 275);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 5;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(690, 277);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(86, 24);
            checkBox1.TabIndex = 6;
            checkBox1.Text = "Suscribe";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(817, 252);
            label1.Name = "label1";
            label1.Size = new Size(103, 20);
            label1.TabIndex = 7;
            label1.Text = "Select a topic ";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(690, 412);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 8;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(690, 389);
            label2.Name = "label2";
            label2.Size = new Size(142, 20);
            label2.TabIndex = 9;
            label2.Text = "Write server adresse";
            label2.Click += label2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1017, 530);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(checkBox1);
            Controls.Add(comboBox1);
            Controls.Add(button2);
            Controls.Add(richTextBox2);
            Controls.Add(Set);
            Controls.Add(richTextBox1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Client Program";
            FormClosing += form_is_closing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private RichTextBox richTextBox1;
        private Button Set;
        private RichTextBox richTextBox2;
        private Button button2;
        private ComboBox comboBox1;
        private CheckBox checkBox1;
        private Label label1;
        private TextBox textBox1;
        private Label label2;
    }
}
