# Image Interpolation Lab

A grayscale image processing tool built with C# WinForms. **Every image algorithm is written by hand**; no image processing library is used. The focus is comparing three interpolation methods for image zoom and rotation.

## Features

| Feature | Description |
|---|---|
| Threshold | Sets each pixel to 0 or 255 based on a threshold value |
| Levels | Quantizes the 256 gray levels into a given number of levels |
| Zoom | Scales the image up or down by a factor, using nearest-neighbor, bilinear or bicubic interpolation |
| Rotate | Rotates the image about its center by a given angle, using nearest-neighbor, bilinear or bicubic interpolation |

## Interpolation

Zoom and rotation both use **inverse mapping**: for each pixel of the output image, compute its coordinates in the source image, then interpolate from the surrounding pixels.

| Method | Neighborhood | Weights |
|---|---|---|
| Nearest neighbor | 1 pixel | Rounds to the nearest pixel |
| Bilinear | 2×2 | `w(x) = 1 − \|x\|`, product of the x and y weights |
| Bicubic | 4×4 | Keys cubic convolution kernel, a = −0.5 |

Border handling: neighbors that fall outside the source image are skipped, and the result is divided by the sum of the weights actually used, so edges do not darken. After rotation, areas that map outside the source image are filled with black.

## Project structure

```
ImageInterpolationLab/
├─ ImageInterpolationLab.slnx
├─ ImageInterpolationLab/
│  ├─ Form1.cs            ← all image algorithms
│  ├─ Form1.Designer.cs   ← UI layout
│  └─ Program.cs
└─ tools/
   └─ to_gray8.py         ← converts any image to an 8-bit grayscale BMP (uses Pillow; only for preparing test images)
```

## Build

Requirements: Windows and Visual Studio (.NET Framework 4.7.2, x64).

Reading, saving and displaying images use the iImage library provided by the course, which is **not included in this repository**. Before building, put these files in `ImageInterpolationLab/`, and put `iImage_x64.dll` next to the executable:

```
iImage_x64.cs   iType.cs   iVision_x64.cs   iVisionErr.cs   iImage_x64.dll
```

Then open `ImageInterpolationLab.slnx`, select the x64 platform, and press F5.

## Usage

1. Click **LoadImage** to open an 8-bit grayscale BMP or TIFF. Convert a color image first with `python tools/to_gray8.py <image>`.
2. Enter a threshold, number of levels, zoom factor or rotation angle in the text box, then click the matching button.
3. Click **SaveImage** to save the result.
