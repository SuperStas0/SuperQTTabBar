using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QTTabBarLib
{
	partial class PluginAboutForm : DpiAwareForm
	{
		public PluginAboutForm(PluginInformation pi, Rectangle rctParent)
		{
			this.InitializeComponent();
			this.Font = Graphic.CreateDefaultFont();
			base.SuspendLayout();
			this.Text = pi.Name;
			this.pbLargeImage.Image = pi.ImageLarge;
			this.lblName.Text = pi.Name;
			this.lblAuthor.Text = pi.Author;
			this.tbPath.Text = pi.Path;
			this.lblVersion.Text = pi.Version;
			if (pi.LastUpdate == DateTime.MinValue)
			{
				try
				{
					FileInfo fileInfo = new FileInfo(pi.Path);
					if (fileInfo.Exists)
					{
						this.lblDate.Text = fileInfo.LastWriteTime.ToShortDateString();
					}
					goto IL_DB;
				}
				catch
				{
					goto IL_DB;
				}
			}
			this.lblDate.Text = pi.LastUpdate.ToShortDateString();
			IL_DB:
			this.llblURL.Text = pi.SupportURL;
			this.tbDescription.Text = pi.Description;
			this.lblName.Font = new Font(this.Font.FontFamily, 12f, FontStyle.Bold);
			this.pbCertificated.Image = (pi.Certificated ? Resources_Image.certificated : SystemIcons.Warning.ToBitmap());
			base.ResumeLayout();
			base.Location = new Point(rctParent.X + (rctParent.Width - base.Width) / 2, rctParent.Y + (rctParent.Height - base.Height) / 2);
			float scalingFromPoint = DpiManager.GetScalingFromPoint(base.Location);
			this.pbLargeImage.Size = new Size(Graphic.ScaleBy(scalingFromPoint, 24), Graphic.ScaleBy(scalingFromPoint, 24));
			base.ScaleBeforeHandleIsCreated(base.Location);
		}

		void PluginAboutForm_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		void llblURL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			if (!string.IsNullOrWhiteSpace(this.llblURL.Text))
			{
				Process.Start(this.llblURL.Text);
			}
		}

		void btnOK_Click(object sender, EventArgs e)
		{
			base.Close();
		}
	}
}
