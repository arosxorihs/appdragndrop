namespace appdragndrop
{
    partial class Form1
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
            this.webViewBlockly = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.webViewBlockly)).BeginInit();
            this.SuspendLayout();
            // 
            // webViewBlockly
            // 
            this.webViewBlockly.AllowExternalDrop = true;
            this.webViewBlockly.CreationProperties = null;
            this.webViewBlockly.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webViewBlockly.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webViewBlockly.Location = new System.Drawing.Point(0, 0);
            this.webViewBlockly.Name = "webViewBlockly";
            this.webViewBlockly.Size = new System.Drawing.Size(800, 450);
            this.webViewBlockly.TabIndex = 1;
            this.webViewBlockly.ZoomFactor = 1D;
            this.webViewBlockly.Click += new System.EventHandler(this.webViewBlockly_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.webViewBlockly);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.webViewBlockly)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Microsoft.Web.WebView2.WinForms.WebView2 webViewBlockly;
    }
}

