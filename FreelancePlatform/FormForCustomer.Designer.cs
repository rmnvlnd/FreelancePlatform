namespace FreelancePlatform
{
    partial class FormForCustomer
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
            this.DGVZ = new System.Windows.Forms.DataGridView();
            this.logz = new System.Windows.Forms.Label();
            this.Who = new System.Windows.Forms.Label();
            this.Rait = new System.Windows.Forms.Label();
            this.TakeInfo = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Obratno = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DGVZ)).BeginInit();
            this.SuspendLayout();
            // 
            // DGVZ
            // 
            this.DGVZ.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.DGVZ.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVZ.Location = new System.Drawing.Point(149, 95);
            this.DGVZ.Name = "DGVZ";
            this.DGVZ.Size = new System.Drawing.Size(529, 221);
            this.DGVZ.TabIndex = 0;
            // 
            // logz
            // 
            this.logz.AutoSize = true;
            this.logz.BackColor = System.Drawing.Color.Transparent;
            this.logz.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.logz.Location = new System.Drawing.Point(146, 79);
            this.logz.Name = "logz";
            this.logz.Size = new System.Drawing.Size(38, 13);
            this.logz.TabIndex = 1;
            this.logz.Text = "Логин";
            // 
            // Who
            // 
            this.Who.AutoSize = true;
            this.Who.BackColor = System.Drawing.Color.Transparent;
            this.Who.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Who.Location = new System.Drawing.Point(245, 319);
            this.Who.Name = "Who";
            this.Who.Size = new System.Drawing.Size(74, 13);
            this.Who.TabIndex = 2;
            this.Who.Text = "Исполнитель";
            // 
            // Rait
            // 
            this.Rait.AutoSize = true;
            this.Rait.BackColor = System.Drawing.Color.Transparent;
            this.Rait.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Rait.Location = new System.Drawing.Point(263, 332);
            this.Rait.Name = "Rait";
            this.Rait.Size = new System.Drawing.Size(116, 13);
            this.Rait.TabIndex = 3;
            this.Rait.Text = "Рейтинг исполнителя";
            // 
            // TakeInfo
            // 
            this.TakeInfo.BackColor = System.Drawing.Color.Transparent;
            this.TakeInfo.BackgroundImage = global::FreelancePlatform.Properties.Resources._3b90e5c02516486773350cc25971b4c2;
            this.TakeInfo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.TakeInfo.Location = new System.Drawing.Point(149, 348);
            this.TakeInfo.Name = "TakeInfo";
            this.TakeInfo.Size = new System.Drawing.Size(230, 27);
            this.TakeInfo.TabIndex = 4;
            this.TakeInfo.Text = "Посмотреть";
            this.TakeInfo.UseVisualStyleBackColor = false;
            this.TakeInfo.Click += new System.EventHandler(this.TakeInfo_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(146, 319);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Имя исполнителя";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(146, 332);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Рейтинг исполнителя";
            // 
            // Obratno
            // 
            this.Obratno.BackgroundImage = global::FreelancePlatform.Properties.Resources._3b90e5c02516486773350cc25971b4c2;
            this.Obratno.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Obratno.Location = new System.Drawing.Point(12, 12);
            this.Obratno.Name = "Obratno";
            this.Obratno.Size = new System.Drawing.Size(75, 23);
            this.Obratno.TabIndex = 7;
            this.Obratno.Text = "Назад";
            this.Obratno.UseVisualStyleBackColor = true;
            this.Obratno.Click += new System.EventHandler(this.Obratno_Click);
            // 
            // FormForCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::FreelancePlatform.Properties.Resources._3b90e5c02516486773350cc25971b4c2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Obratno);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TakeInfo);
            this.Controls.Add(this.Rait);
            this.Controls.Add(this.Who);
            this.Controls.Add(this.logz);
            this.Controls.Add(this.DGVZ);
            this.Name = "FormForCustomer";
            this.Text = "Форма заказчика";
            ((System.ComponentModel.ISupportInitialize)(this.DGVZ)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DGVZ;
        private System.Windows.Forms.Label logz;
        private System.Windows.Forms.Label Who;
        private System.Windows.Forms.Label Rait;
        private System.Windows.Forms.Button TakeInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Obratno;
    }
}