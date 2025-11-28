namespace ANTI_CHEATING_EXAM
{
    partial class frmPendingApprovals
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
            this.dvgPending = new System.Windows.Forms.DataGridView();
            this.btnApprovee = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dvgPending)).BeginInit();
            this.SuspendLayout();
            // 
            // dvgPending
            // 
            this.dvgPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgPending.Location = new System.Drawing.Point(298, 127);
            this.dvgPending.Name = "dvgPending";
            this.dvgPending.Size = new System.Drawing.Size(435, 165);
            this.dvgPending.TabIndex = 0;
            // 
            // btnApprovee
            // 
            this.btnApprovee.Location = new System.Drawing.Point(370, 397);
            this.btnApprovee.Name = "btnApprovee";
            this.btnApprovee.Size = new System.Drawing.Size(127, 30);
            this.btnApprovee.TabIndex = 1;
            this.btnApprovee.Text = "button1";
            this.btnApprovee.UseVisualStyleBackColor = true;
            this.btnApprovee.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // btnReject
            // 
            this.btnReject.Location = new System.Drawing.Point(682, 328);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(330, 70);
            this.btnReject.TabIndex = 2;
            this.btnReject.Text = "button1";
            this.btnReject.UseVisualStyleBackColor = true;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // frmPendingApprovals
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 628);
            this.Controls.Add(this.btnReject);
            this.Controls.Add(this.btnApprovee);
            this.Controls.Add(this.dvgPending);
            this.Name = "frmPendingApprovals";
            this.Text = "frmPendingApprovals";
            ((System.ComponentModel.ISupportInitialize)(this.dvgPending)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dvgPending;
        private System.Windows.Forms.Button btnApprovee;
        private System.Windows.Forms.Button btnReject;
    }
}