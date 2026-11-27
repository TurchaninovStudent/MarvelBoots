namespace MarvelBoots.AppForms
{
    partial class OrderForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderForm));
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonConfirmAccent = new System.Windows.Forms.Button();
            this.labelTotal = new System.Windows.Forms.Label();
            this.buttonDeleteAccent = new System.Windows.Forms.Button();
            this.buttonEditAccent = new System.Windows.Forms.Button();
            this.labelDate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonActionAccent
            // 
            this.buttonActionAccent.Text = "Выйти";
            this.buttonActionAccent.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // title
            // 
            this.title.Size = new System.Drawing.Size(135, 23);
            this.title.Text = "Список товаров";
            // 
            // splitContainer
            // 
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.labelDate);
            this.splitContainer.Panel1.Controls.Add(this.buttonEditAccent);
            this.splitContainer.Panel1.Controls.Add(this.buttonDeleteAccent);
            this.splitContainer.Panel1.Controls.Add(this.labelTotal);
            this.splitContainer.Panel1.Controls.Add(this.buttonConfirmAccent);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.flowLayoutPanel1);
            this.splitContainer.Panel2.Padding = new System.Windows.Forms.Padding(20, 0, 20, 20);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(20, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(744, 337);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // buttonConfirmAccent
            // 
            this.buttonConfirmAccent.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("buttonConfirmAccent.BackgroundImage")));
            this.buttonConfirmAccent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.buttonConfirmAccent.Location = new System.Drawing.Point(676, 51);
            this.buttonConfirmAccent.Name = "buttonConfirmAccent";
            this.buttonConfirmAccent.Size = new System.Drawing.Size(44, 44);
            this.buttonConfirmAccent.TabIndex = 8;
            this.buttonConfirmAccent.UseVisualStyleBackColor = true;
            this.buttonConfirmAccent.Click += new System.EventHandler(this.buttonConfirmAccent_Click);
            // 
            // labelTotal
            // 
            this.labelTotal.AutoSize = true;
            this.labelTotal.Font = new System.Drawing.Font("Calibri", 10.25F);
            this.labelTotal.Location = new System.Drawing.Point(361, 63);
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new System.Drawing.Size(107, 17);
            this.labelTotal.TabIndex = 11;
            this.labelTotal.Text = "Итого по заказу: ";
            // 
            // buttonDeleteAccent
            // 
            this.buttonDeleteAccent.BackgroundImage = global::MarvelBoots.Properties.Resources.cancel;
            this.buttonDeleteAccent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.buttonDeleteAccent.Location = new System.Drawing.Point(626, 51);
            this.buttonDeleteAccent.Name = "buttonDeleteAccent";
            this.buttonDeleteAccent.Size = new System.Drawing.Size(44, 44);
            this.buttonDeleteAccent.TabIndex = 12;
            this.buttonDeleteAccent.UseVisualStyleBackColor = true;
            this.buttonDeleteAccent.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonEditAccent
            // 
            this.buttonEditAccent.BackgroundImage = global::MarvelBoots.Properties.Resources.pencil;
            this.buttonEditAccent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.buttonEditAccent.Location = new System.Drawing.Point(576, 51);
            this.buttonEditAccent.Name = "buttonEditAccent";
            this.buttonEditAccent.Size = new System.Drawing.Size(44, 44);
            this.buttonEditAccent.TabIndex = 13;
            this.buttonEditAccent.UseVisualStyleBackColor = true;
            this.buttonEditAccent.Click += new System.EventHandler(this.buttonEdit_Click);
            // 
            // labelDate
            // 
            this.labelDate.AutoSize = true;
            this.labelDate.Font = new System.Drawing.Font("Calibri", 10.25F);
            this.labelDate.Location = new System.Drawing.Point(223, 65);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(43, 17);
            this.labelDate.TabIndex = 14;
            this.labelDate.Text = "Дата: ";
            // 
            // OrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Name = "OrderForm";
            this.Text = "LoginForm";
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel1.PerformLayout();
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button buttonConfirmAccent;
        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.Button buttonEditAccent;
        private System.Windows.Forms.Button buttonDeleteAccent;
        private System.Windows.Forms.Label labelDate;
    }
}