namespace ImageInterpolationLab
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_loadimage = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btn_threshold = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_intensity = new System.Windows.Forms.TextBox();
            this.btn_levels = new System.Windows.Forms.Button();
            this.txt_levels = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_zoom = new System.Windows.Forms.Button();
            this.txt_zoom = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_rotate = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_rotate = new System.Windows.Forms.Button();
            this.btn_zoom_nn = new System.Windows.Forms.Button();
            this.btn_zoom_bilinear = new System.Windows.Forms.Button();
            this.btn_rotate_nn = new System.Windows.Forms.Button();
            this.btn_rotate_bilinear = new System.Windows.Forms.Button();
            this.btn_saveimage = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_loadimage
            // 
            this.btn_loadimage.Location = new System.Drawing.Point(38, 105);
            this.btn_loadimage.Name = "btn_loadimage";
            this.btn_loadimage.Size = new System.Drawing.Size(140, 43);
            this.btn_loadimage.TabIndex = 0;
            this.btn_loadimage.Text = "LoadImage";
            this.btn_loadimage.UseVisualStyleBackColor = true;
            this.btn_loadimage.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(576, 105);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(440, 439);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
            // 
            // btn_threshold
            // 
            this.btn_threshold.Location = new System.Drawing.Point(38, 172);
            this.btn_threshold.Name = "btn_threshold";
            this.btn_threshold.Size = new System.Drawing.Size(140, 43);
            this.btn_threshold.TabIndex = 2;
            this.btn_threshold.Text = "Threshold";
            this.btn_threshold.UseVisualStyleBackColor = true;
            this.btn_threshold.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(201, 184);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 21);
            this.label1.TabIndex = 3;
            this.label1.Text = "Threshold:";
            // 
            // txt_intensity
            // 
            this.txt_intensity.Location = new System.Drawing.Point(306, 183);
            this.txt_intensity.Name = "txt_intensity";
            this.txt_intensity.Size = new System.Drawing.Size(100, 22);
            this.txt_intensity.TabIndex = 4;
            // 
            // btn_levels
            // 
            this.btn_levels.Location = new System.Drawing.Point(38, 243);
            this.btn_levels.Name = "btn_levels";
            this.btn_levels.Size = new System.Drawing.Size(140, 43);
            this.btn_levels.TabIndex = 6;
            this.btn_levels.Text = "Levels";
            this.btn_levels.UseVisualStyleBackColor = true;
            this.btn_levels.Click += new System.EventHandler(this.btn_levels_Click);
            // 
            // txt_levels
            // 
            this.txt_levels.Location = new System.Drawing.Point(306, 252);
            this.txt_levels.Name = "txt_levels";
            this.txt_levels.Size = new System.Drawing.Size(100, 22);
            this.txt_levels.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(201, 252);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 21);
            this.label2.TabIndex = 7;
            this.label2.Text = "Threshold:";
            // 
            // btn_zoom
            // 
            this.btn_zoom.Location = new System.Drawing.Point(38, 319);
            this.btn_zoom.Name = "btn_zoom";
            this.btn_zoom.Size = new System.Drawing.Size(137, 43);
            this.btn_zoom.TabIndex = 9;
            this.btn_zoom.Text = "Zoom (Bicubic)";
            this.btn_zoom.UseVisualStyleBackColor = true;
            this.btn_zoom.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // txt_zoom
            // 
            this.txt_zoom.Location = new System.Drawing.Point(306, 328);
            this.txt_zoom.Name = "txt_zoom";
            this.txt_zoom.Size = new System.Drawing.Size(100, 22);
            this.txt_zoom.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(201, 328);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 21);
            this.label3.TabIndex = 10;
            this.label3.Text = "Threshold:";
            // 
            // txt_rotate
            // 
            this.txt_rotate.Location = new System.Drawing.Point(306, 429);
            this.txt_rotate.Name = "txt_rotate";
            this.txt_rotate.Size = new System.Drawing.Size(100, 22);
            this.txt_rotate.TabIndex = 14;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(201, 429);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 21);
            this.label4.TabIndex = 13;
            this.label4.Text = "Threshold:";
            // 
            // btn_rotate
            // 
            this.btn_rotate.Location = new System.Drawing.Point(38, 420);
            this.btn_rotate.Name = "btn_rotate";
            this.btn_rotate.Size = new System.Drawing.Size(137, 43);
            this.btn_rotate.TabIndex = 12;
            this.btn_rotate.Text = "Rotate (Bicubic)";
            this.btn_rotate.UseVisualStyleBackColor = true;
            this.btn_rotate.Click += new System.EventHandler(this.btn_rotate_Click);
            // 
            // btn_zoom_nn
            // 
            this.btn_zoom_nn.Location = new System.Drawing.Point(38, 368);
            this.btn_zoom_nn.Name = "btn_zoom_nn";
            this.btn_zoom_nn.Size = new System.Drawing.Size(137, 30);
            this.btn_zoom_nn.TabIndex = 15;
            this.btn_zoom_nn.Text = "Zoom (Nearest)";
            this.btn_zoom_nn.UseVisualStyleBackColor = true;
            this.btn_zoom_nn.Click += new System.EventHandler(this.btn_zoom_nn_Click);
            // 
            // btn_zoom_bilinear
            // 
            this.btn_zoom_bilinear.Location = new System.Drawing.Point(190, 368);
            this.btn_zoom_bilinear.Name = "btn_zoom_bilinear";
            this.btn_zoom_bilinear.Size = new System.Drawing.Size(137, 30);
            this.btn_zoom_bilinear.TabIndex = 16;
            this.btn_zoom_bilinear.Text = "Zoom (Bilinear)";
            this.btn_zoom_bilinear.UseVisualStyleBackColor = true;
            this.btn_zoom_bilinear.Click += new System.EventHandler(this.btn_zoom_bilinear_Click);
            // 
            // btn_rotate_nn
            // 
            this.btn_rotate_nn.Location = new System.Drawing.Point(38, 469);
            this.btn_rotate_nn.Name = "btn_rotate_nn";
            this.btn_rotate_nn.Size = new System.Drawing.Size(137, 30);
            this.btn_rotate_nn.TabIndex = 17;
            this.btn_rotate_nn.Text = "Rotate (Nearest)";
            this.btn_rotate_nn.UseVisualStyleBackColor = true;
            this.btn_rotate_nn.Click += new System.EventHandler(this.btn_rotate_nn_Click);
            // 
            // btn_rotate_bilinear
            // 
            this.btn_rotate_bilinear.Location = new System.Drawing.Point(190, 469);
            this.btn_rotate_bilinear.Name = "btn_rotate_bilinear";
            this.btn_rotate_bilinear.Size = new System.Drawing.Size(137, 30);
            this.btn_rotate_bilinear.TabIndex = 18;
            this.btn_rotate_bilinear.Text = "Rotate (Bilinear)";
            this.btn_rotate_bilinear.UseVisualStyleBackColor = true;
            this.btn_rotate_bilinear.Click += new System.EventHandler(this.btn_rotate_bilinear_Click);
            // 
            // btn_saveimage
            // 
            this.btn_saveimage.Location = new System.Drawing.Point(201, 105);
            this.btn_saveimage.Name = "btn_saveimage";
            this.btn_saveimage.Size = new System.Drawing.Size(140, 43);
            this.btn_saveimage.TabIndex = 19;
            this.btn_saveimage.Text = "SaveImage";
            this.btn_saveimage.UseVisualStyleBackColor = true;
            this.btn_saveimage.Click += new System.EventHandler(this.btn_saveimage_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1112, 698);
            this.Controls.Add(this.btn_saveimage);
            this.Controls.Add(this.btn_rotate_bilinear);
            this.Controls.Add(this.btn_rotate_nn);
            this.Controls.Add(this.btn_zoom_bilinear);
            this.Controls.Add(this.btn_zoom_nn);
            this.Controls.Add(this.txt_rotate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btn_rotate);
            this.Controls.Add(this.txt_zoom);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btn_zoom);
            this.Controls.Add(this.txt_levels);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_levels);
            this.Controls.Add(this.txt_intensity);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_threshold);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_loadimage);
            this.Name = "Form1";
            this.Text = "Image Interpolation Lab";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_loadimage;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btn_threshold;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_intensity;
        private System.Windows.Forms.Button btn_levels;
        private System.Windows.Forms.TextBox txt_levels;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_zoom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_zoom;
        private System.Windows.Forms.TextBox txt_rotate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_rotate;
        private System.Windows.Forms.Button btn_zoom_nn;
        private System.Windows.Forms.Button btn_zoom_bilinear;
        private System.Windows.Forms.Button btn_rotate_nn;
        private System.Windows.Forms.Button btn_rotate_bilinear;
        private System.Windows.Forms.Button btn_saveimage;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}

