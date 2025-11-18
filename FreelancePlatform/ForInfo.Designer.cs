namespace FreelancePlatform
{
    partial class ForInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForInfo));
            this.btnAddProject = new System.Windows.Forms.Button();
            this.btnMyOrders = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAddProject
            // 
            this.btnAddProject.BackgroundImage = global::FreelancePlatform.Properties.Resources._6f1aa8c37f2410590a4a4d6707c15a91;
            this.btnAddProject.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAddProject.Location = new System.Drawing.Point(233, 254);
            this.btnAddProject.Name = "btnAddProject";
            this.btnAddProject.Size = new System.Drawing.Size(362, 38);
            this.btnAddProject.TabIndex = 1;
            this.btnAddProject.Text = "Опубликовать заказ";
            this.btnAddProject.UseVisualStyleBackColor = true;
            this.btnAddProject.Click += new System.EventHandler(this.btnAddProject_Click);
            // 
            // btnMyOrders
            // 
            this.btnMyOrders.BackgroundImage = global::FreelancePlatform.Properties.Resources._6f1aa8c37f2410590a4a4d6707c15a91;
            this.btnMyOrders.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.btnMyOrders.Location = new System.Drawing.Point(233, 214);
            this.btnMyOrders.Name = "btnMyOrders";
            this.btnMyOrders.Size = new System.Drawing.Size(362, 38);
            this.btnMyOrders.TabIndex = 2;
            this.btnMyOrders.Text = "Перейти к заказам";
            this.btnMyOrders.UseVisualStyleBackColor = true;
            this.btnMyOrders.Click += new System.EventHandler(this.btnMyOrders_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(237, 119);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(358, 92);
            this.label1.TabIndex = 3;
            this.label1.Text = resources.GetString("label1.Text");
            // 
            // ForInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::FreelancePlatform.Properties.Resources._6f1aa8c37f2410590a4a4d6707c15a91;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnMyOrders);
            this.Controls.Add(this.btnAddProject);
            this.Name = "ForInfo";
            this.Text = "Информирование";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnAddProject;
        private System.Windows.Forms.Button btnMyOrders;
        private System.Windows.Forms.Label label1;
    }
}