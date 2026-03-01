namespace Lb2
{
    partial class MainForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            panel1 = new Panel();
            solveButton = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            stepLabel = new Label();
            label5 = new Label();
            deltaLabel = new Label();
            stateVarLabel = new Label();
            label4 = new Label();
            label3 = new Label();
            panel3 = new Panel();
            label2 = new Label();
            chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(solveButton);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(13, 13);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(327, 377);
            panel1.TabIndex = 0;
            // 
            // solveButton
            // 
            solveButton.Font = new Font("Segoe UI", 12F);
            solveButton.Location = new Point(13, 315);
            solveButton.Name = "solveButton";
            solveButton.Size = new Size(301, 49);
            solveButton.TabIndex = 2;
            solveButton.Text = "Решить";
            solveButton.UseVisualStyleBackColor = true;
            solveButton.Click += solveButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 10);
            label1.Name = "label1";
            label1.Size = new Size(136, 20);
            label1.TabIndex = 1;
            label1.Text = "Исходная система";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.SystemLb2;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(13, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(301, 276);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(stepLabel);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(deltaLabel);
            panel2.Controls.Add(stateVarLabel);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(13, 396);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(327, 267);
            panel2.TabIndex = 1;
            // 
            // stepLabel
            // 
            stepLabel.AutoSize = true;
            stepLabel.BorderStyle = BorderStyle.Fixed3D;
            stepLabel.Location = new Point(13, 206);
            stepLabel.Name = "stepLabel";
            stepLabel.Size = new Size(2, 22);
            stepLabel.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 186);
            label5.Name = "label5";
            label5.Size = new Size(143, 20);
            label5.TabIndex = 4;
            label5.Text = "Подобранный шаг:";
            // 
            // deltaLabel
            // 
            deltaLabel.AutoSize = true;
            deltaLabel.BorderStyle = BorderStyle.Fixed3D;
            deltaLabel.Location = new Point(13, 134);
            deltaLabel.Name = "deltaLabel";
            deltaLabel.Size = new Size(2, 22);
            deltaLabel.TabIndex = 3;
            // 
            // stateVarLabel
            // 
            stateVarLabel.AutoSize = true;
            stateVarLabel.BorderStyle = BorderStyle.Fixed3D;
            stateVarLabel.Location = new Point(13, 54);
            stateVarLabel.Name = "stateVarLabel";
            stateVarLabel.Size = new Size(2, 22);
            stateVarLabel.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 114);
            label4.Name = "label4";
            label4.Size = new Size(286, 20);
            label4.TabIndex = 1;
            label4.Text = "Значение относительной погрешности:";
            // 
            // label3
            // 
            label3.Location = new Point(13, 10);
            label3.Name = "label3";
            label3.Size = new Size(269, 44);
            label3.TabIndex = 0;
            label3.Text = "Значение переменной состояния в конце интервала интегрирования:";
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = SystemColors.Control;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(chart);
            panel3.Location = new Point(346, 13);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(10);
            panel3.Size = new Size(896, 650);
            panel3.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 10);
            label2.Name = "label2";
            label2.Size = new Size(132, 20);
            label2.TabIndex = 1;
            label2.Text = "Графики функций";
            // 
            // chart
            // 
            chart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea2.Name = "ChartArea1";
            chart.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chart.Legends.Add(legend2);
            chart.Location = new Point(13, 33);
            chart.Name = "chart";
            chart.Size = new Size(870, 604);
            chart.TabIndex = 0;
            chart.Text = "chart1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(1255, 676);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "MainForm";
            Padding = new Padding(10);
            Text = "Численное решение системы ОДУ";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chart).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label label1;
        private PictureBox pictureBox1;
        private Button solveButton;
        private Label label2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private Label label3;
        private Label stateVarLabel;
        private Label label4;
        private Label deltaLabel;
        private Label stepLabel;
        private Label label5;
    }
}
