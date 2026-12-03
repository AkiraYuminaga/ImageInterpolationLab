using MiM_iVision;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace ImageInterpolationLab
{
    public partial class Form1 : Form
    {
        public IntPtr GrayImage = iImage.CreateGrayiImage();
        public IntPtr hbitmap;
        E_iVision_ERRORS err = E_iVision_ERRORS.E_NULL;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "BMP and TIFF files (*.bmp;*.tif)|*.bmp;*.tif|BMP files (*.bmp)|*.bmp|TIFF files (*.tif)|*.tif|All files (*.*)|*.*";
            string filepath;
            E_iVision_ERRORS err = E_iVision_ERRORS.E_NULL;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filepath = openFileDialog1.FileName;
                err = iImage.iReadImage(GrayImage, filepath);
                if (err == E_iVision_ERRORS.E_OK)
                {
                    hbitmap = iImage.iGetBitmapAddress(GrayImage);
                    if (pictureBox1.Image != null)
                    {
                        pictureBox1.Image.Dispose();
                    }
                    pictureBox1.Image = System.Drawing.Image.FromHbitmap(hbitmap);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    pictureBox1.Refresh();
                }
            }
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            iImage.DestroyiImage(GrayImage);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int Width = iImage.GetWidth(GrayImage);        // Get image width
            int Height = iImage.GetHeight(GrayImage);      // Get image height
            int Threshold = Convert.ToInt32(txt_intensity.Text);

            byte[,] Graymatrix = new byte[Height, Width];
            err = iImage.iPointerFromiImage(GrayImage, ref Graymatrix[0, 0], Width, Height);
            if (err != E_iVision_ERRORS.E_OK)              // Check the status from functions
            {
                MessageBox.Show(err.ToString(), "ERROR");  // This will open a MessagBox for warning.
                return;                                    // End "Binary Threshold Event Function" 
            }
            // start sliding the matrix
            for (int i = 0; i < Height; i++)               // i index for cols ( 0~Hight-1)(Because that matrix index is start from 0)
            {
                for (int j = 0; j < Width; j++)            // j index for rows ( 0~Width-1)
                {
                    if (Graymatrix[i, j] < Threshold)      // Compare if the image intensity of each pixel smaller than threshold
                        Graymatrix[i, j] = 0;              // Set pixel to 0 (Black)
                    else
                        Graymatrix[i, j] = 255;            // Set pixel to 1 (White)
                }
            }

            IntPtr imgPtr = iImage.iVarPtr(ref Graymatrix[0, 0]);
            err = iImage.iPointerToiImage(GrayImage, imgPtr, Width, Height);
            if (err != E_iVision_ERRORS.E_OK)              // Check the status from functions
            {
                MessageBox.Show(err.ToString(), "Error");
                return;
            }

            hbitmap = iImage.iGetBitmapAddress(GrayImage); // transform to hbitmap for PictureBox
            if (pictureBox1.Image != null)                 //If there is an image on the Picturebox
                pictureBox1.Image.Dispose();               //clear Picturebox image
            pictureBox1.Image = System.Drawing.Image.FromHbitmap(hbitmap); // shows image
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;        //Set PictureBox size mode
            pictureBox1.Refresh();                         // refresh to update the Picturebox

        }

        private void btn_levels_Click(object sender, EventArgs e)
        {
            int Width = iImage.GetWidth(GrayImage);        // Get image width
            int Height = iImage.GetHeight(GrayImage);      // Get image height
            int Level = Convert.ToInt32(txt_levels.Text);
            int factor = 256 / Level;

            if (factor == 0)
                factor = 1;

            byte[,] Graymatrix = new byte[Height, Width];
            err = iImage.iPointerFromiImage(GrayImage, ref Graymatrix[0, 0], Width, Height);
            if (err != E_iVision_ERRORS.E_OK)              // Check the status from functions
            {
                MessageBox.Show(err.ToString(), "ERROR");  // This will open a MessageBox for warning.
                return;                                    // End "Levels Event Function"
            }

            for (int i  = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    int originalValue = Graymatrix[i, j];
                    int reducedValue = (originalValue / factor) * factor;
                    Graymatrix[i, j] = (byte)reducedValue;
                }
            }

            IntPtr imgPtr = iImage.iVarPtr(ref Graymatrix[0, 0]);
            err = iImage.iPointerToiImage(GrayImage, imgPtr, Width, Height);
            if (err != E_iVision_ERRORS.E_OK)              // Check the status from functions
            {
                MessageBox.Show(err.ToString(), "Error");
                return;
            }

            hbitmap = iImage.iGetBitmapAddress(GrayImage); // transform to hbitmap for PictureBox
            if (pictureBox1.Image != null)                 //If there is an image on the Picturebox
                pictureBox1.Image.Dispose();               //clear Picturebox image
            pictureBox1.Image = System.Drawing.Image.FromHbitmap(hbitmap); // shows image
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;        //Set PictureBox size mode
            pictureBox1.Refresh();                         // refresh to update the Picturebox

        }

        private double CubicWeight(double x)
        {
            double a = -0.5; // Cubic interpolation parameter
            double absX = Math.Abs(x);
            double result = 0;

            if (absX <= 1.0)
                result = (a + 2.0) * Math.Pow(absX, 3) - (a + 3.0) * Math.Pow(absX, 2) + 1;
            else if (absX < 2.0)
                result = (-0.5 * Math.Pow(absX, 3) + 2.5 * Math.Pow(absX, 2) - 4.0 * absX + 2.0);
            else
                result = 0;

            return result;
        }

        private double LinearWeight(double x)
        {
            double absX = Math.Abs(x);
            double result = 0;

            if (absX < 1.0)
                result = 1.0 - absX;    // Linear interpolation weight
            else
                result = 0;

            return result;
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            int Width = iImage.GetWidth(GrayImage);        // Get image width
            int Height = iImage.GetHeight(GrayImage);      // Get image height
            double scaleFactor = Convert.ToDouble(txt_zoom.Text);

            int newWidth = (int)(Width * scaleFactor);
            int newHeight = (int)(Height * scaleFactor);

            byte[,] Graymatrix = new byte[Height, Width];
            err = iImage.iPointerFromiImage(GrayImage, ref Graymatrix[0, 0], Width, Height);
            if (err != E_iVision_ERRORS.E_OK)              // Check the status from functions
            {
                MessageBox.Show(err.ToString(), "Error");
                return;
            }

            byte[,] newMatrix = new byte[newHeight, newWidth];
            for (int i = 0; i < newHeight; i++)
            {
                for (int j = 0; j < newWidth; j++)
                {

                    double origX = j / scaleFactor;
                    double origY = i / scaleFactor;

                    int xInt = (int)Math.Floor(origX);
                    int yInt = (int)Math.Floor(origY);

                    double u = origX - xInt;
                    double v = origY - yInt;

                    double sum = 0;
                    double weightSum = 0;

                    for (int n = -1; n <= 2; n++)
                    {
                        for (int m = -1; m <= 2; m++)
                        {
                            int xIndex = xInt + m;
                            int yIndex = yInt + n;

                            if (xIndex >= 0 && xIndex < Width && yIndex >= 0 && yIndex < Height)
                            {
                                double weight = CubicWeight(m - u) * CubicWeight(n - v);
                                sum += Graymatrix[yIndex, xIndex] * weight;
                                weightSum += weight;
                            }
                        }
                    }

                    if (weightSum != 0)
                    {
                        sum /= weightSum;
                    }
                    newMatrix[i, j] = (byte)(Math.Max(0, Math.Min(255, Math.Round(sum)))); // Clamp value to [0, 255]
                }
            }

            err = iImage.iImageResize(GrayImage, newWidth, newHeight);
            if (err != E_iVision_ERRORS.E_OK)
            {
                MessageBox.Show(err.ToString(), "Resize Error");
                return;
            }

            IntPtr imgPtr = iImage.iVarPtr(ref newMatrix[0, 0]);
            err = iImage.iPointerToiImage(GrayImage, imgPtr, newWidth, newHeight);
            if (err != E_iVision_ERRORS.E_OK)
            {
                MessageBox.Show(err.ToString(), "Pointer Error");
                return;
            }

            hbitmap = iImage.iGetBitmapAddress(GrayImage);
            if (pictureBox1.Image != null)
                pictureBox1.Image.Dispose();
            pictureBox1.Image = System.Drawing.Image.FromHbitmap(hbitmap);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.Refresh();

        }

        private void btn_zoom_nn_Click(object sender, EventArgs e)
        {
            int Width = iImage.GetWidth(GrayImage);        // Get image width
            int Height = iImage.GetHeight(GrayImage);      // Get image height
            double scaleFactor = Convert.ToDouble(txt_zoom.Text);

            int newWidth = (int)(Width * scaleFactor);
            int newHeight = (int)(Height * scaleFactor);

            byte[,] Graymatrix = new byte[Height, Width];
            err = iImage.iPointerFromiImage(GrayImage, ref Graymatrix[0, 0], Width, Height);
            if (err != E_iVision_ERRORS.E_OK)              // Check the status from functions
            {
                MessageBox.Show(err.ToString(), "Error");
                return;
            }

            byte[,] newMatrix = new byte[newHeight, newWidth];
            for (int i = 0; i < newHeight; i++)
            {
                for (int j = 0; j < newWidth; j++)
                {
                    double origX = j / scaleFactor;
                    double origY = i / scaleFactor;

                    int xIndex = (int)Math.Floor(origX + 0.5);    // Nearest pixel
                    int yIndex = (int)Math.Floor(origY + 0.5);

                    if (xIndex > Width - 1) xIndex = Width - 1;   // Keep index inside the image
                    if (yIndex > Height - 1) yIndex = Height - 1;

                    newMatrix[i, j] = Graymatrix[yIndex, xIndex];
                }
            }

            err = iImage.iImageResize(GrayImage, newWidth, newHeight);
            if (err != E_iVision_ERRORS.E_OK)
            {
                MessageBox.Show(err.ToString(), "Resize Error");
                return;
            }

            IntPtr imgPtr = iImage.iVarPtr(ref newMatrix[0, 0]);
            err = iImage.iPointerToiImage(GrayImage, imgPtr, newWidth, newHeight);
            if (err != E_iVision_ERRORS.E_OK)
            {
                MessageBox.Show(err.ToString(), "Pointer Error");
                return;
            }

            hbitmap = iImage.iGetBitmapAddress(GrayImage);
            if (pictureBox1.Image != null)
                pictureBox1.Image.Dispose();
            pictureBox1.Image = System.Drawing.Image.FromHbitmap(hbitmap);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.Refresh();

        }

        private void btn_zoom_bilinear_Click(object sender, EventArgs e)
        {
            int Width = iImage.GetWidth(GrayImage);        // Get image width
            int Height = iImage.GetHeight(GrayImage);      // Get image height
            double scaleFactor = Convert.ToDouble(txt_zoom.Text);

            int newWidth = (int)(Width * scaleFactor);
            int newHeight = (int)(Height * scaleFactor);

            byte[,] Graymatrix = new byte[Height, Width];
            err = iImage.iPointerFromiImage(GrayImage, ref Graymatrix[0, 0], Width, Height);
            if (err != E_iVision_ERRORS.E_OK)              // Check the status from functions
            {
                MessageBox.Show(err.ToString(), "Error");
                return;
            }

            byte[,] newMatrix = new byte[newHeight, newWidth];
            for (int i = 0; i < newHeight; i++)
            {
                for (int j = 0; j < newWidth; j++)
                {
                    double origX = j / scaleFactor;
                    double origY = i / scaleFactor;

                    int xInt = (int)Math.Floor(origX);
                    int yInt = (int)Math.Floor(origY);

                    double u = origX - xInt;
                    double v = origY - yInt;

                    double sum = 0;
                    double weightSum = 0;

                    for (int n = 0; n <= 1; n++)               // 2 x 2 neighbors
                    {
                        for (int m = 0; m <= 1; m++)
                        {
                            int xIndex = xInt + m;
                            int yIndex = yInt + n;

                            if (xIndex >= 0 && xIndex < Width && yIndex >= 0 && yIndex < Height)
                            {
                                double weight = LinearWeight(m - u) * LinearWeight(n - v);
                                sum += Graymatrix[yIndex, xIndex] * weight;
                                weightSum += weight;
                            }
                        }
                    }

                    if (weightSum != 0)
                    {
                        sum /= weightSum;
                    }
                    newMatrix[i, j] = (byte)(Math.Max(0, Math.Min(255, Math.Round(sum)))); // Clamp value to [0, 255]
                }
            }

            err = iImage.iImageResize(GrayImage, newWidth, newHeight);
            if (err != E_iVision_ERRORS.E_OK)
            {
                MessageBox.Show(err.ToString(), "Resize Error");
                return;
            }

            IntPtr imgPtr = iImage.iVarPtr(ref newMatrix[0, 0]);
            err = iImage.iPointerToiImage(GrayImage, imgPtr, newWidth, newHeight);
            if (err != E_iVision_ERRORS.E_OK)
            {
                MessageBox.Show(err.ToString(), "Pointer Error");
                return;
            }

            hbitmap = iImage.iGetBitmapAddress(GrayImage);
            if (pictureBox1.Image != null)
                pictureBox1.Image.Dispose();
            pictureBox1.Image = System.Drawing.Image.FromHbitmap(hbitmap);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.Refresh();

        }

        private void btn_rotate_Click(object sender, EventArgs e)
        {
            int Width = iImage.GetWidth(GrayImage);        // Get image width
            int Height = iImage.GetHeight(GrayImage);      // Get image height
            double angle = Convert.ToDouble(txt_rotate.Text) * Math.PI / 180.0; // Convert degrees to radians

            byte[,] Graymatrix = new byte[Height, Width];
            err = iImage.iPointerFromiImage(GrayImage, ref Graymatrix[0, 0], Width, Height);
            if (err != E_iVision_ERRORS.E_OK)              // Check the status from functions
            {
                MessageBox.Show(err.ToString(), "Error");
                return;
            }

            byte[,] newMatrix = new byte[Height, Width];

            double centerX = Width / 2.0;
            double centerY = Height / 2.0;

            double cosTheta = Math.Cos(angle);
            double sinTheta = Math.Sin(angle);

            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    double origX = (j - centerX) * cosTheta + (i - centerY) * sinTheta + centerX;
                    double origY = -(j - centerX) * sinTheta + (i - centerY) * cosTheta + centerY;

                    int xInt = (int)Math.Floor(origX);
                    int yInt = (int)Math.Floor(origY);

                    double u = origX - xInt;
                    double v = origY - yInt;

                    double sum = 0;
                    double weightSum = 0;

                    for (int n = -1; n <= 2; n++)
                    {
                        for (int m = -1; m <= 2; m++)
                        {
                            int xIndex = xInt + m;
                            int yIndex = yInt + n;

                            if (xIndex >= 0 && xIndex < Width && yIndex >= 0 && yIndex < Height)
                            {
                                double weight = CubicWeight(m - u) * CubicWeight(n - v);
                                sum += Graymatrix[yIndex, xIndex] * weight;
                                weightSum += weight;
                            }
                        }
                    }

                    if (weightSum != 0)
                    {
                        sum /= weightSum;
                    }

                    newMatrix[i, j] = (byte)(Math.Max(0, Math.Min(255, Math.Round(sum)))); // Clamp value to [0, 255]
                }
            }

            IntPtr imgPtr = iImage.iVarPtr(ref newMatrix[0, 0]);
            err = iImage.iPointerToiImage(GrayImage, imgPtr, Width, Height);
            if (err != E_iVision_ERRORS.E_OK)
            {
                MessageBox.Show(err.ToString(), "Pointer Error");
                return;
            }

            hbitmap = iImage.iGetBitmapAddress(GrayImage);
            if (pictureBox1.Image != null)
                pictureBox1.Image.Dispose();
            pictureBox1.Image = System.Drawing.Image.FromHbitmap(hbitmap);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.Refresh();

        }

        private void btn_rotate_nn_Click(object sender, EventArgs e)
        {
            int Width = iImage.GetWidth(GrayImage);        // Get image width
            int Height = iImage.GetHeight(GrayImage);      // Get image height
            double angle = Convert.ToDouble(txt_rotate.Text) * Math.PI / 180.0; // Convert degrees to radians

            byte[,] Graymatrix = new byte[Height, Width];
            err = iImage.iPointerFromiImage(GrayImage, ref Graymatrix[0, 0], Width, Height);
            if (err != E_iVision_ERRORS.E_OK)              // Check the status from functions
            {
                MessageBox.Show(err.ToString(), "Error");
                return;
            }

            byte[,] newMatrix = new byte[Height, Width];

            double centerX = Width / 2.0;
            double centerY = Height / 2.0;

            double cosTheta = Math.Cos(angle);
            double sinTheta = Math.Sin(angle);

            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    double origX = (j - centerX) * cosTheta + (i - centerY) * sinTheta + centerX;
                    double origY = -(j - centerX) * sinTheta + (i - centerY) * cosTheta + centerY;

                    int xIndex = (int)Math.Floor(origX + 0.5);    // Nearest pixel
                    int yIndex = (int)Math.Floor(origY + 0.5);

                    if (xIndex >= 0 && xIndex < Width && yIndex >= 0 && yIndex < Height)
                        newMatrix[i, j] = Graymatrix[yIndex, xIndex];
                    else
                        newMatrix[i, j] = 0;                       // Outside the image: black
                }
            }

            IntPtr imgPtr = iImage.iVarPtr(ref newMatrix[0, 0]);
            err = iImage.iPointerToiImage(GrayImage, imgPtr, Width, Height);
            if (err != E_iVision_ERRORS.E_OK)
            {
                MessageBox.Show(err.ToString(), "Pointer Error");
                return;
            }

            hbitmap = iImage.iGetBitmapAddress(GrayImage);
            if (pictureBox1.Image != null)
                pictureBox1.Image.Dispose();
            pictureBox1.Image = System.Drawing.Image.FromHbitmap(hbitmap);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.Refresh();

        }

        private void btn_rotate_bilinear_Click(object sender, EventArgs e)
        {
            int Width = iImage.GetWidth(GrayImage);        // Get image width
            int Height = iImage.GetHeight(GrayImage);      // Get image height
            double angle = Convert.ToDouble(txt_rotate.Text) * Math.PI / 180.0; // Convert degrees to radians

            byte[,] Graymatrix = new byte[Height, Width];
            err = iImage.iPointerFromiImage(GrayImage, ref Graymatrix[0, 0], Width, Height);
            if (err != E_iVision_ERRORS.E_OK)              // Check the status from functions
            {
                MessageBox.Show(err.ToString(), "Error");
                return;
            }

            byte[,] newMatrix = new byte[Height, Width];

            double centerX = Width / 2.0;
            double centerY = Height / 2.0;

            double cosTheta = Math.Cos(angle);
            double sinTheta = Math.Sin(angle);

            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    double origX = (j - centerX) * cosTheta + (i - centerY) * sinTheta + centerX;
                    double origY = -(j - centerX) * sinTheta + (i - centerY) * cosTheta + centerY;

                    int xInt = (int)Math.Floor(origX);
                    int yInt = (int)Math.Floor(origY);

                    double u = origX - xInt;
                    double v = origY - yInt;

                    double sum = 0;
                    double weightSum = 0;

                    for (int n = 0; n <= 1; n++)               // 2 x 2 neighbors
                    {
                        for (int m = 0; m <= 1; m++)
                        {
                            int xIndex = xInt + m;
                            int yIndex = yInt + n;

                            if (xIndex >= 0 && xIndex < Width && yIndex >= 0 && yIndex < Height)
                            {
                                double weight = LinearWeight(m - u) * LinearWeight(n - v);
                                sum += Graymatrix[yIndex, xIndex] * weight;
                                weightSum += weight;
                            }
                        }
                    }

                    if (weightSum != 0)
                    {
                        sum /= weightSum;
                    }

                    newMatrix[i, j] = (byte)(Math.Max(0, Math.Min(255, Math.Round(sum)))); // Clamp value to [0, 255]
                }
            }

            IntPtr imgPtr = iImage.iVarPtr(ref newMatrix[0, 0]);
            err = iImage.iPointerToiImage(GrayImage, imgPtr, Width, Height);
            if (err != E_iVision_ERRORS.E_OK)
            {
                MessageBox.Show(err.ToString(), "Pointer Error");
                return;
            }

            hbitmap = iImage.iGetBitmapAddress(GrayImage);
            if (pictureBox1.Image != null)
                pictureBox1.Image.Dispose();
            pictureBox1.Image = System.Drawing.Image.FromHbitmap(hbitmap);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.Refresh();

        }

        private void btn_saveimage_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "BMP files (*.bmp)|*.bmp|TIFF files (*.tif)|*.tif";
            string filepath;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filepath = saveFileDialog1.FileName;
                err = iImage.iSaveImage(GrayImage, filepath);
                if (err != E_iVision_ERRORS.E_OK)          // Check the status from functions
                {
                    MessageBox.Show(err.ToString(), "Save Error");
                    return;
                }
                MessageBox.Show("Image saved: " + filepath, "Save");
            }
        }
    }
}
