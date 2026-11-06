namespace QTTabBarLib
{
	partial class PluginAboutForm : global::QTTabBarLib.DpiAwareForm
	{
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			this.pbLargeImage = new global::System.Windows.Forms.PictureBox();
			this.lblName = new global::System.Windows.Forms.Label();
			this.lblVersionTitle = new global::System.Windows.Forms.Label();
			this.lblAuthorTitle = new global::System.Windows.Forms.Label();
			this.lblDateTitle = new global::System.Windows.Forms.Label();
			this.lblURLTitle = new global::System.Windows.Forms.Label();
			this.lblDescriptionTitle = new global::System.Windows.Forms.Label();
			this.lblVersion = new global::System.Windows.Forms.Label();
			this.lblAuthor = new global::System.Windows.Forms.Label();
			this.lblDate = new global::System.Windows.Forms.Label();
			this.tbDescription = new global::System.Windows.Forms.TextBox();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.llblURL = new global::QTTabBarLib.QLinkLabel();
			this.lblPathTitle = new global::System.Windows.Forms.Label();
			this.tbPath = new global::System.Windows.Forms.TextBox();
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.pbCertificated = new global::System.Windows.Forms.PictureBox();
			((global::System.ComponentModel.ISupportInitialize)this.pbLargeImage).BeginInit();
			this.tableLayoutPanel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pbCertificated).BeginInit();
			base.SuspendLayout();
			this.pbLargeImage.Location = new global::System.Drawing.Point(31, 16);
			this.pbLargeImage.Margin = new global::System.Windows.Forms.Padding(3, 2, 3, 2);
			this.pbLargeImage.Name = "pbLargeImage";
			this.pbLargeImage.Size = new global::System.Drawing.Size(24, 24);
			this.pbLargeImage.TabIndex = 13;
			this.pbLargeImage.TabStop = false;
			this.lblName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblName.AutoEllipsis = true;
			this.lblName.Location = new global::System.Drawing.Point(115, 12);
			this.lblName.Name = "lblName";
			this.lblName.Size = new global::System.Drawing.Size(420, 42);
			this.lblName.TabIndex = 12;
			this.lblName.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblVersionTitle.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lblVersionTitle.Location = new global::System.Drawing.Point(3, 0);
			this.lblVersionTitle.Margin = new global::System.Windows.Forms.Padding(3, 0, 6, 0);
			this.lblVersionTitle.Name = "lblVersionTitle";
			this.lblVersionTitle.Size = new global::System.Drawing.Size(96, 22);
			this.lblVersionTitle.TabIndex = 0;
			this.lblVersionTitle.Text = "Version";
			this.lblVersionTitle.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.lblAuthorTitle.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lblAuthorTitle.Location = new global::System.Drawing.Point(3, 22);
			this.lblAuthorTitle.Margin = new global::System.Windows.Forms.Padding(3, 0, 6, 0);
			this.lblAuthorTitle.Name = "lblAuthorTitle";
			this.lblAuthorTitle.Size = new global::System.Drawing.Size(96, 22);
			this.lblAuthorTitle.TabIndex = 1;
			this.lblAuthorTitle.Text = "Author";
			this.lblAuthorTitle.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.lblDateTitle.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lblDateTitle.Location = new global::System.Drawing.Point(3, 70);
			this.lblDateTitle.Margin = new global::System.Windows.Forms.Padding(3, 0, 6, 0);
			this.lblDateTitle.Name = "lblDateTitle";
			this.lblDateTitle.Size = new global::System.Drawing.Size(96, 22);
			this.lblDateTitle.TabIndex = 3;
			this.lblDateTitle.Text = "Last Update";
			this.lblDateTitle.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.lblURLTitle.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lblURLTitle.Location = new global::System.Drawing.Point(3, 182);
			this.lblURLTitle.Margin = new global::System.Windows.Forms.Padding(3, 0, 6, 0);
			this.lblURLTitle.Name = "lblURLTitle";
			this.lblURLTitle.Size = new global::System.Drawing.Size(96, 80);
			this.lblURLTitle.TabIndex = 5;
			this.lblURLTitle.Text = "Support URL";
			this.lblURLTitle.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.lblDescriptionTitle.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lblDescriptionTitle.Location = new global::System.Drawing.Point(3, 92);
			this.lblDescriptionTitle.Margin = new global::System.Windows.Forms.Padding(3, 0, 6, 0);
			this.lblDescriptionTitle.Name = "lblDescriptionTitle";
			this.lblDescriptionTitle.Size = new global::System.Drawing.Size(96, 22);
			this.lblDescriptionTitle.TabIndex = 4;
			this.lblDescriptionTitle.Text = "Description";
			this.lblDescriptionTitle.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.lblVersion.AutoSize = true;
			this.lblVersion.Location = new global::System.Drawing.Point(108, 0);
			this.lblVersion.Name = "lblVersion";
			this.lblVersion.Size = new global::System.Drawing.Size(50, 20);
			this.lblVersion.TabIndex = 6;
			this.lblVersion.Text = "0.0.0.0";
			this.lblAuthor.AutoSize = true;
			this.lblAuthor.Location = new global::System.Drawing.Point(108, 22);
			this.lblAuthor.Name = "lblAuthor";
			this.lblAuthor.Size = new global::System.Drawing.Size(81, 20);
			this.lblAuthor.TabIndex = 6;
			this.lblAuthor.Text = "John Smith";
			this.lblDate.AutoSize = true;
			this.lblDate.Location = new global::System.Drawing.Point(108, 70);
			this.lblDate.Name = "lblDate";
			this.lblDate.Size = new global::System.Drawing.Size(85, 20);
			this.lblDate.TabIndex = 8;
			this.lblDate.Text = "2100-01-01";
			this.tbDescription.BackColor = global::System.Drawing.SystemColors.Control;
			this.tbDescription.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.tbDescription.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tbDescription.Location = new global::System.Drawing.Point(108, 95);
			this.tbDescription.Multiline = true;
			this.tbDescription.Name = "tbDescription";
			this.tbDescription.ReadOnly = true;
			this.tbDescription.Size = new global::System.Drawing.Size(412, 84);
			this.tbDescription.TabIndex = 9;
			this.btnOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnOK.Location = new global::System.Drawing.Point(440, 325);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new global::System.Drawing.Size(96, 29);
			this.btnOK.TabIndex = 1;
			this.btnOK.Text = "OK";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
			this.llblURL.AutoEllipsis = true;
			this.llblURL.AutoSize = true;
			this.llblURL.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.llblURL.Location = new global::System.Drawing.Point(108, 182);
			this.llblURL.Name = "llblURL";
			this.llblURL.Size = new global::System.Drawing.Size(412, 80);
			this.llblURL.TabIndex = 10;
			this.llblURL.TabStop = true;
			this.llblURL.Text = "http://sampleurl.com";
			this.llblURL.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llblURL_LinkClicked);
			this.lblPathTitle.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lblPathTitle.Location = new global::System.Drawing.Point(3, 44);
			this.lblPathTitle.Margin = new global::System.Windows.Forms.Padding(3, 0, 6, 0);
			this.lblPathTitle.Name = "lblPathTitle";
			this.lblPathTitle.Size = new global::System.Drawing.Size(96, 26);
			this.lblPathTitle.TabIndex = 2;
			this.lblPathTitle.Text = "Path";
			this.lblPathTitle.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.tbPath.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbPath.BackColor = global::System.Drawing.SystemColors.Control;
			this.tbPath.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.tbPath.Location = new global::System.Drawing.Point(111, 44);
			this.tbPath.Margin = new global::System.Windows.Forms.Padding(6, 0, 3, 3);
			this.tbPath.Name = "tbPath";
			this.tbPath.ReadOnly = true;
			this.tbPath.Size = new global::System.Drawing.Size(409, 20);
			this.tbPath.TabIndex = 7;
			this.tbPath.Text = "C:\\foo\\bar";
			this.tableLayoutPanel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel1.Controls.Add(this.lblVersionTitle, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.lblAuthorTitle, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.lblPathTitle, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.tbDescription, 1, 4);
			this.tableLayoutPanel1.Controls.Add(this.lblDate, 1, 3);
			this.tableLayoutPanel1.Controls.Add(this.tbPath, 1, 2);
			this.tableLayoutPanel1.Controls.Add(this.lblAuthor, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.lblVersion, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.lblURLTitle, 0, 5);
			this.tableLayoutPanel1.Controls.Add(this.lblDateTitle, 0, 3);
			this.tableLayoutPanel1.Controls.Add(this.llblURL, 1, 5);
			this.tableLayoutPanel1.Controls.Add(this.lblDescriptionTitle, 0, 4);
			this.tableLayoutPanel1.Location = new global::System.Drawing.Point(12, 57);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 6;
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new global::System.Drawing.Size(523, 262);
			this.tableLayoutPanel1.TabIndex = 0;
			this.pbCertificated.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.pbCertificated.Location = new global::System.Drawing.Point(500, 16);
			this.pbCertificated.Name = "pbCertificated";
			this.pbCertificated.Size = new global::System.Drawing.Size(32, 32);
			this.pbCertificated.TabIndex = 14;
			this.pbCertificated.TabStop = false;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(548, 366);
			base.Controls.Add(this.pbCertificated);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Controls.Add(this.lblName);
			base.Controls.Add(this.pbLargeImage);
			base.Controls.Add(this.btnOK);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.KeyPreview = true;
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(222, 309);
			base.Name = "PluginAboutForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.PluginAboutForm_KeyDown);
			((global::System.ComponentModel.ISupportInitialize)this.pbLargeImage).EndInit();
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pbCertificated).EndInit();
			base.ResumeLayout(false);
		}

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.PictureBox pbLargeImage;

		global::System.Windows.Forms.Label lblName;

		global::System.Windows.Forms.Label lblVersionTitle;

		global::System.Windows.Forms.Label lblAuthorTitle;

		global::System.Windows.Forms.Label lblDateTitle;

		global::System.Windows.Forms.Label lblURLTitle;

		global::System.Windows.Forms.Label lblDescriptionTitle;

		global::System.Windows.Forms.Label lblVersion;

		global::System.Windows.Forms.Label lblAuthor;

		global::System.Windows.Forms.Label lblDate;

		global::System.Windows.Forms.TextBox tbDescription;

		global::System.Windows.Forms.Button btnOK;

		global::QTTabBarLib.QLinkLabel llblURL;

		global::System.Windows.Forms.Label lblPathTitle;

		global::System.Windows.Forms.TextBox tbPath;

		global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		global::System.Windows.Forms.PictureBox pbCertificated;
	}
}
