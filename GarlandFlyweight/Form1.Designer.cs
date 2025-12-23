namespace GarlandFlyweight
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
            PanelCanvas = new Panel();
            panelRight = new Panel();
            lblStats = new Label();
            chkOnlyWarm = new CheckBox();
            btnRandomBlink = new Button();
            numCount = new NumericUpDown();
            btnToggleAll = new Button();
            label1 = new Label();
            btnGenerate = new Button();
            PanelCanvas.SuspendLayout();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).BeginInit();
            SuspendLayout();
            // 
            // PanelCanvas
            // 
            PanelCanvas.BackColor = Color.White;
            PanelCanvas.BorderStyle = BorderStyle.FixedSingle;
            PanelCanvas.Controls.Add(panelRight);
            PanelCanvas.Dock = DockStyle.Fill;
            PanelCanvas.Location = new Point(0, 0);
            PanelCanvas.Name = "PanelCanvas";
            PanelCanvas.Size = new Size(1347, 472);
            PanelCanvas.TabIndex = 0;
            PanelCanvas.Paint += PanelCanvas_Paint;
            PanelCanvas.MouseClick += PanelCanvas_MouseClick;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(lblStats);
            panelRight.Controls.Add(chkOnlyWarm);
            panelRight.Controls.Add(btnRandomBlink);
            panelRight.Controls.Add(numCount);
            panelRight.Controls.Add(btnToggleAll);
            panelRight.Controls.Add(label1);
            panelRight.Controls.Add(btnGenerate);
            panelRight.Dock = DockStyle.Left;
            panelRight.Location = new Point(0, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(260, 470);
            panelRight.TabIndex = 0;
            // 
            // lblStats
            // 
            lblStats.AutoSize = true;
            lblStats.Location = new Point(11, 315);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(0, 20);
            lblStats.TabIndex = 4;
            // 
            // chkOnlyWarm
            // 
            chkOnlyWarm.AutoSize = true;
            chkOnlyWarm.Location = new Point(11, 274);
            chkOnlyWarm.Name = "chkOnlyWarm";
            chkOnlyWarm.Size = new Size(157, 24);
            chkOnlyWarm.TabIndex = 1;
            chkOnlyWarm.Text = "Лише теплі+жовті";
            chkOnlyWarm.UseVisualStyleBackColor = true;
            // 
            // btnRandomBlink
            // 
            btnRandomBlink.Location = new Point(11, 226);
            btnRandomBlink.Name = "btnRandomBlink";
            btnRandomBlink.Size = new Size(187, 29);
            btnRandomBlink.TabIndex = 3;
            btnRandomBlink.Text = "Випадкове мерехтіння";
            btnRandomBlink.UseVisualStyleBackColor = true;
            // 
            // numCount
            // 
            numCount.Location = new Point(11, 54);
            numCount.Name = "numCount";
            numCount.Size = new Size(150, 27);
            numCount.TabIndex = 1;
            // 
            // btnToggleAll
            // 
            btnToggleAll.Location = new Point(11, 177);
            btnToggleAll.Name = "btnToggleAll";
            btnToggleAll.Size = new Size(187, 29);
            btnToggleAll.TabIndex = 2;
            btnToggleAll.Text = "ON/OFF всі";
            btnToggleAll.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 31);
            label1.Name = "label1";
            label1.Size = new Size(143, 20);
            label1.TabIndex = 1;
            label1.Text = "Кількість лампочок";
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(11, 128);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(187, 29);
            btnGenerate.TabIndex = 1;
            btnGenerate.Text = "Згенерувати";
            btnGenerate.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1347, 472);
            Controls.Add(PanelCanvas);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            PanelCanvas.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelCanvas;
        private Panel panelRight;
        private Label lblStats;
        private CheckBox chkOnlyWarm;
        private Button btnRandomBlink;
        private NumericUpDown numCount;
        private Button btnToggleAll;
        private Label label1;
        private Button btnGenerate;
    }
}
