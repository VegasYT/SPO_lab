namespace Lab4_Variant9
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxNum1 = new System.Windows.Forms.TextBox();
            this.textBoxNum2 = new System.Windows.Forms.TextBox();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.buttonCallFunc = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.labelCode = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            
            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 15);
            this.label1.Text = "Первое число (a):";
            
            // textBoxNum1
            this.textBoxNum1.Location = new System.Drawing.Point(140, 17);
            this.textBoxNum1.Name = "textBoxNum1";
            this.textBoxNum1.Size = new System.Drawing.Size(200, 23);
            
            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 15);
            this.label2.Text = "Второе число (b):";
            
            // textBoxNum2
            this.textBoxNum2.Location = new System.Drawing.Point(140, 52);
            this.textBoxNum2.Name = "textBoxNum2";
            this.textBoxNum2.Size = new System.Drawing.Size(200, 23);
            
            // buttonCallFunc
            this.buttonCallFunc.Location = new System.Drawing.Point(140, 90);
            this.buttonCallFunc.Name = "buttonCallFunc";
            this.buttonCallFunc.Size = new System.Drawing.Size(200, 30);
            this.buttonCallFunc.Text = "Вызов функции";
            this.buttonCallFunc.UseVisualStyleBackColor = true;
            this.buttonCallFunc.Click += new System.EventHandler(this.buttonCallFunc_Click);
            
            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 15);
            this.label3.Text = "Результат (a * b):";
            
            // textBoxResult
            this.textBoxResult.Location = new System.Drawing.Point(140, 132);
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.Size = new System.Drawing.Size(200, 23);
            this.textBoxResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            
            // groupBox1
            this.groupBox1.Controls.Add(this.labelCode);
            this.groupBox1.Location = new System.Drawing.Point(20, 175);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(500, 150);
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ассемблерный код";
            
            // labelCode
            this.labelCode.AutoSize = true;
            this.labelCode.Font = new System.Drawing.Font("Consolas", 10F);
            this.labelCode.Location = new System.Drawing.Point(15, 25);
            this.labelCode.Name = "labelCode";
            this.labelCode.Size = new System.Drawing.Size(400, 85);
            this.labelCode.Text = "mov eax, [esp+4]\nimul eax, [esp+8]\njo overflow\nret 8";
            
            // Form2
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 350);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.textBoxResult);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.buttonCallFunc);
            this.Controls.Add(this.textBoxNum2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxNum1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Вызов низкоуровневых функций";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxNum1;
        private System.Windows.Forms.TextBox textBoxNum2;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button buttonCallFunc;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label labelCode;
    }
}