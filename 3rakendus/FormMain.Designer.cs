namespace Tund7
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnOpenForm1;
        private Button btnOpenForm2;
        private Button btnOpenForm3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnOpenForm1 = new Button();
            btnOpenForm2 = new Button();
            btnOpenForm3 = new Button();
            SuspendLayout();
            // 
            // btnOpenForm1
            // 
            btnOpenForm1.Location = new Point(30, 30);
            btnOpenForm1.Name = "btnOpenForm1";
            btnOpenForm1.Size = new Size(120, 40);
            btnOpenForm1.TabIndex = 0;
            btnOpenForm1.Text = "Ava PicViewer";
            btnOpenForm1.Click += btnOpenForm1_Click;
            // 
            // btnOpenForm2
            // 
            btnOpenForm2.Location = new Point(30, 80);
            btnOpenForm2.Name = "btnOpenForm2";
            btnOpenForm2.Size = new Size(120, 40);
            btnOpenForm2.TabIndex = 1;
            btnOpenForm2.Text = "Ava MathQuiz";
            btnOpenForm2.Click += btnOpenForm2_Click;
            // 
            // btnOpenForm3
            // 
            btnOpenForm3.Location = new Point(30, 130);
            btnOpenForm3.Name = "btnOpenForm3";
            btnOpenForm3.Size = new Size(120, 40);
            btnOpenForm3.TabIndex = 2;
            btnOpenForm3.Text = "Ava MatchingGame";
            btnOpenForm3.Click += btnOpenForm3_Click;
            // 
            // FormMain
            // 
            ClientSize = new Size(200, 200);
            Controls.Add(btnOpenForm1);
            Controls.Add(btnOpenForm2);
            Controls.Add(btnOpenForm3);
            Name = "FormMain";
            Text = "Select a Form";
            ResumeLayout(false);
        }
    }
}