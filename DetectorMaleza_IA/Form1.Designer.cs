namespace DetectorMaleza_IA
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
            btnLoad = new Button();
            pbResult = new PictureBox();
            pbOriginal = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            lblStatus = new Label();
            lblInference = new Label();
            lblMetrics = new Label();
            ((System.ComponentModel.ISupportInitialize)pbResult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbOriginal).BeginInit();
            SuspendLayout();
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(21, 556);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(517, 44);
            btnLoad.TabIndex = 0;
            btnLoad.Text = "Cargar";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // pbResult
            // 
            pbResult.Location = new Point(654, 111);
            pbResult.Name = "pbResult";
            pbResult.Size = new Size(517, 423);
            pbResult.SizeMode = PictureBoxSizeMode.StretchImage;
            pbResult.TabIndex = 2;
            pbResult.TabStop = false;
            // 
            // pbOriginal
            // 
            pbOriginal.Location = new Point(21, 111);
            pbOriginal.Name = "pbOriginal";
            pbOriginal.Size = new Size(517, 423);
            pbOriginal.SizeMode = PictureBoxSizeMode.StretchImage;
            pbOriginal.TabIndex = 3;
            pbOriginal.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 93);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 4;
            label1.Text = "Original";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(654, 93);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 5;
            label2.Text = "Resultado";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(455, 45);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 30);
            lblStatus.TabIndex = 6;
            lblStatus.Click += lblStatus_Click;
            // 
            // lblInference
            // 
            lblInference.AutoSize = true;
            lblInference.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInference.Location = new Point(654, 537);
            lblInference.Name = "lblInference";
            lblInference.Size = new Size(56, 17);
            lblInference.TabIndex = 7;
            lblInference.Text = "Tiempo:";
            lblInference.Click += label4_Click;
            // 
            // lblMetrics
            // 
            lblMetrics.AutoSize = true;
            lblMetrics.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMetrics.ForeColor = Color.Red;
            lblMetrics.Location = new Point(918, 537);
            lblMetrics.Name = "lblMetrics";
            lblMetrics.Size = new Size(88, 21);
            lblMetrics.TabIndex = 8;
            lblMetrics.Text = "% invasión:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1194, 636);
            Controls.Add(lblMetrics);
            Controls.Add(lblInference);
            Controls.Add(lblStatus);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pbOriginal);
            Controls.Add(pbResult);
            Controls.Add(btnLoad);
            Name = "Form1";
            Text = "Detector de maleza";
            ((System.ComponentModel.ISupportInitialize)pbResult).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbOriginal).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoad;
        private PictureBox pbResult;
        private PictureBox pbOriginal;
        private Label label1;
        private Label label2;
        private Label lblStatus;
        private Label lblInference;
        private Label lblMetrics;
    }
}
