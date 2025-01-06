namespace MBS.ui
{
    partial class ConfirmationDialog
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfirmationDialog));
            Confirmbut = new Button();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // Confirmbut
            // 
            Confirmbut.Font = new Font("Segoe UI", 9F);
            Confirmbut.Location = new Point(236, 122);
            Confirmbut.Margin = new Padding(3, 4, 3, 4);
            Confirmbut.Name = "Confirmbut";
            Confirmbut.Size = new Size(100, 25);
            Confirmbut.TabIndex = 2;
            Confirmbut.Text = "OK";
            Confirmbut.UseVisualStyleBackColor = true;
            Confirmbut.Click += Confirmbut_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F);
            button1.Location = new Point(342, 122);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(100, 25);
            button1.TabIndex = 3;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 22);
            label1.Name = "label1";
            label1.Size = new Size(202, 15);
            label1.TabIndex = 4;
            label1.Text = "Do you want to update the modules?";
            // 
            // label2
            // 
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Location = new Point(4, 112);
            label2.Name = "label2";
            label2.Size = new Size(447, 2);
            label2.TabIndex = 5;
            // 
            // ConfirmationDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(454, 152);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(Confirmbut);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "ConfirmationDialog";
            Text = "Confirm";
            StartPosition = System.Windows.Forms.FormStartPosition.Manual; // Set StartPosition to Manual
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Button Confirmbut;
        private Button button1;
        private Label label1;
        private Label label2;
    }
}