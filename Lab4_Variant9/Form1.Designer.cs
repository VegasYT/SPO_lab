namespace Lab4_Variant9
{
    partial class Form1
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buttonLoadBinary = new System.Windows.Forms.Button();
            this.buttonSaveBinary = new System.Windows.Forms.Button();
            this.buttonAddRecord = new System.Windows.Forms.Button();
            this.dataGridViewRecords = new System.Windows.Forms.DataGridView();
            
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.buttonMultiply = new System.Windows.Forms.Button();
            this.textBoxNum2 = new System.Windows.Forms.TextBox();
            this.textBoxNum1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.labelConditionResult = new System.Windows.Forms.Label();
            this.buttonCheckCondition = new System.Windows.Forms.Button();
            this.buttonRun = new System.Windows.Forms.Button();
            this.buttonBuild = new System.Windows.Forms.Button();
            this.listBoxOutput = new System.Windows.Forms.ListBox();
            this.richTextBoxCode = new System.Windows.Forms.RichTextBox();
            
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRecords)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            
            // groupBox1
            this.groupBox1.Controls.Add(this.buttonLoadBinary);
            this.groupBox1.Controls.Add(this.buttonSaveBinary);
            this.groupBox1.Controls.Add(this.buttonAddRecord);
            this.groupBox1.Controls.Add(this.dataGridViewRecords);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(500, 300);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Работа с записями доступа";
            
            // dataGridViewRecords
            this.dataGridViewRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRecords.Location = new System.Drawing.Point(6, 22);
            this.dataGridViewRecords.Name = "dataGridViewRecords";
            this.dataGridViewRecords.Size = new System.Drawing.Size(488, 200);
            this.dataGridViewRecords.TabIndex = 0;
            this.dataGridViewRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRecords.MultiSelect = false;
            
            // buttonAddRecord
            this.buttonAddRecord.Location = new System.Drawing.Point(6, 228);
            this.buttonAddRecord.Name = "buttonAddRecord";
            this.buttonAddRecord.Size = new System.Drawing.Size(150, 30);
            this.buttonAddRecord.TabIndex = 1;
            this.buttonAddRecord.Text = "Добавить запись";
            this.buttonAddRecord.UseVisualStyleBackColor = true;
            this.buttonAddRecord.Click += new System.EventHandler(this.buttonAddRecord_Click);
            
            // buttonSaveBinary
            this.buttonSaveBinary.Location = new System.Drawing.Point(162, 228);
            this.buttonSaveBinary.Name = "buttonSaveBinary";
            this.buttonSaveBinary.Size = new System.Drawing.Size(150, 30);
            this.buttonSaveBinary.TabIndex = 2;
            this.buttonSaveBinary.Text = "Сохранить Binary";
            this.buttonSaveBinary.UseVisualStyleBackColor = true;
            this.buttonSaveBinary.Click += new System.EventHandler(this.buttonSaveBinary_Click);
            
            // buttonLoadBinary
            this.buttonLoadBinary.Location = new System.Drawing.Point(318, 228);
            this.buttonLoadBinary.Name = "buttonLoadBinary";
            this.buttonLoadBinary.Size = new System.Drawing.Size(150, 30);
            this.buttonLoadBinary.TabIndex = 3;
            this.buttonLoadBinary.Text = "Загрузить Binary";
            this.buttonLoadBinary.UseVisualStyleBackColor = true;
            this.buttonLoadBinary.Click += new System.EventHandler(this.buttonLoadBinary_Click);
            
            // groupBox2
            this.groupBox2.Controls.Add(this.textBoxResult);
            this.groupBox2.Controls.Add(this.buttonMultiply);
            this.groupBox2.Controls.Add(this.textBoxNum2);
            this.groupBox2.Controls.Add(this.textBoxNum1);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(518, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(300, 150);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Низкоуровневая функция";
            
            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Число 1:";
            
            // textBoxNum1
            this.textBoxNum1.Location = new System.Drawing.Point(100, 22);
            this.textBoxNum1.Name = "textBoxNum1";
            this.textBoxNum1.Size = new System.Drawing.Size(180, 23);
            this.textBoxNum1.TabIndex = 1;
            
            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Число 2:";
            
            // textBoxNum2
            this.textBoxNum2.Location = new System.Drawing.Point(100, 51);
            this.textBoxNum2.Name = "textBoxNum2";
            this.textBoxNum2.Size = new System.Drawing.Size(180, 23);
            this.textBoxNum2.TabIndex = 3;
            
            // buttonMultiply
            this.buttonMultiply.Location = new System.Drawing.Point(100, 80);
            this.buttonMultiply.Name = "buttonMultiply";
            this.buttonMultiply.Size = new System.Drawing.Size(180, 25);
            this.buttonMultiply.TabIndex = 4;
            this.buttonMultiply.Text = "Вычислить";
            this.buttonMultiply.UseVisualStyleBackColor = true;
            this.buttonMultiply.Click += new System.EventHandler(this.buttonMultiply_Click);
            
            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 114);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "Результат:";
            
            // textBoxResult
            this.textBoxResult.Location = new System.Drawing.Point(100, 111);
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.Size = new System.Drawing.Size(180, 23);
            this.textBoxResult.TabIndex = 6;
            
            // groupBox3
            this.groupBox3.Controls.Add(this.labelConditionResult);
            this.groupBox3.Controls.Add(this.buttonCheckCondition);
            this.groupBox3.Controls.Add(this.buttonRun);
            this.groupBox3.Controls.Add(this.buttonBuild);
            this.groupBox3.Controls.Add(this.listBoxOutput);
            this.groupBox3.Controls.Add(this.richTextBoxCode);
            this.groupBox3.Location = new System.Drawing.Point(12, 318);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(806, 280);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Анализатор условий (if-else)";
            
            // richTextBoxCode
            this.richTextBoxCode.Location = new System.Drawing.Point(6, 22);
            this.richTextBoxCode.Name = "richTextBoxCode";
            this.richTextBoxCode.Size = new System.Drawing.Size(400, 150);
            this.richTextBoxCode.TabIndex = 0;
            this.richTextBoxCode.Text = "if (login.Length >= 5)\n{\n    // Логин валиден\n}\nelse\n{\n    // Логин слишком короткий\n}";
            
            // listBoxOutput
            this.listBoxOutput.FormattingEnabled = true;
            this.listBoxOutput.ItemHeight = 15;
            this.listBoxOutput.Location = new System.Drawing.Point(412, 22);
            this.listBoxOutput.Name = "listBoxOutput";
            this.listBoxOutput.Size = new System.Drawing.Size(388, 150);
            this.listBoxOutput.TabIndex = 1;
            
            // buttonBuild
            this.buttonBuild.Location = new System.Drawing.Point(6, 178);
            this.buttonBuild.Name = "buttonBuild";
            this.buttonBuild.Size = new System.Drawing.Size(120, 30);
            this.buttonBuild.TabIndex = 2;
            this.buttonBuild.Text = "Build";
            this.buttonBuild.UseVisualStyleBackColor = true;
            this.buttonBuild.Click += new System.EventHandler(this.buttonBuild_Click);
            
            // buttonRun
            this.buttonRun.Location = new System.Drawing.Point(132, 178);
            this.buttonRun.Name = "buttonRun";
            this.buttonRun.Size = new System.Drawing.Size(120, 30);
            this.buttonRun.TabIndex = 3;
            this.buttonRun.Text = "Run";
            this.buttonRun.UseVisualStyleBackColor = true;
            this.buttonRun.Click += new System.EventHandler(this.buttonRun_Click);
            
            // buttonCheckCondition
            this.buttonCheckCondition.Location = new System.Drawing.Point(258, 178);
            this.buttonCheckCondition.Name = "buttonCheckCondition";
            this.buttonCheckCondition.Size = new System.Drawing.Size(148, 30);
            this.buttonCheckCondition.TabIndex = 4;
            this.buttonCheckCondition.Text = "Проверить условие";
            this.buttonCheckCondition.UseVisualStyleBackColor = true;
            this.buttonCheckCondition.Click += new System.EventHandler(this.buttonCheckCondition_Click);
            
            // labelConditionResult
            this.labelConditionResult.AutoSize = true;
            this.labelConditionResult.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelConditionResult.ForeColor = System.Drawing.Color.Green;
            this.labelConditionResult.Location = new System.Drawing.Point(6, 220);
            this.labelConditionResult.Name = "labelConditionResult";
            this.labelConditionResult.Size = new System.Drawing.Size(200, 19);
            this.labelConditionResult.TabIndex = 5;
            this.labelConditionResult.Text = "Результат проверки условия";
            this.labelConditionResult.Visible = false;

            this.buttonOpenLowLevel = new System.Windows.Forms.Button();
            // buttonOpenLowLevel
            this.buttonOpenLowLevel.Location = new System.Drawing.Point(518, 168);
            this.buttonOpenLowLevel.Name = "buttonOpenLowLevel";
            this.buttonOpenLowLevel.Size = new System.Drawing.Size(300, 35);
            this.buttonOpenLowLevel.TabIndex = 3;
            this.buttonOpenLowLevel.Text = "Вызов низкоуровневых функций";
            this.buttonOpenLowLevel.UseVisualStyleBackColor = true;
            this.buttonOpenLowLevel.Click += new System.EventHandler(this.buttonOpenLowLevel_Click);
            
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 610);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonOpenLowLevel);
            this.Name = "Form1";
            this.Text = "Lab 4 - Variant 9";
            
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRecords)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridViewRecords;
        private System.Windows.Forms.Button buttonAddRecord;
        private System.Windows.Forms.Button buttonSaveBinary;
        private System.Windows.Forms.Button buttonLoadBinary;
        
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxNum1;
        private System.Windows.Forms.TextBox textBoxNum2;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button buttonMultiply;
        
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RichTextBox richTextBoxCode;
        private System.Windows.Forms.ListBox listBoxOutput;
        private System.Windows.Forms.Button buttonBuild;
        private System.Windows.Forms.Button buttonRun;
        private System.Windows.Forms.Button buttonCheckCondition;
        private System.Windows.Forms.Label labelConditionResult;
        private System.Windows.Forms.Button buttonOpenLowLevel;
    }
}