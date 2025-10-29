namespace Hanoi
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
            tb1 = new TextBox();
            tb2 = new TextBox();
            btnSolve = new Button();
            SuspendLayout();
            // 
            // tb1
            // 
            tb1.Location = new Point(170, 67);
            tb1.Multiline = true;
            tb1.Name = "tb1";
            tb1.Size = new Size(460, 90);
            tb1.TabIndex = 0;
            // 
            // tb2
            // 
            tb2.Location = new Point(170, 260);
            tb2.Multiline = true;
            tb2.Name = "tb2";
            tb2.Size = new Size(460, 90);
            tb2.TabIndex = 1;
            // 
            // btnSolve
            // 
            btnSolve.Location = new Point(353, 194);
            btnSolve.Name = "btnSolve";
            btnSolve.Size = new Size(94, 29);
            btnSolve.TabIndex = 2;
            btnSolve.Text = "Solve";
            btnSolve.UseVisualStyleBackColor = true;
            btnSolve.Click += btnSolve_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSolve);
            Controls.Add(tb2);
            Controls.Add(tb1);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tb1;
        private TextBox tb2;
        private Button btnSolve;
    }
}
