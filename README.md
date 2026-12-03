# Image Interpolation Lab

以 C# WinForms 實作的灰階影像處理工具，**所有影像演算法都是自己寫的**，沒有使用任何影像處理套件。重點是比較三種插值法在影像縮放與旋轉上的差異。

## 功能

| 功能 | 說明 |
|---|---|
| 二值化（Threshold） | 依門檻值把每個像素設成 0 或 255 |
| 灰階層級縮減（Levels） | 把 256 階灰階量化成指定的層級數 |
| 縮放（Zoom） | 依倍率放大或縮小，可選最近鄰、雙線性、雙三次插值 |
| 旋轉（Rotate） | 以影像中心旋轉指定角度，可選最近鄰、雙線性、雙三次插值 |

## 插值法

縮放與旋轉都用**反向映射**：對輸出影像的每個像素，反推它在原圖的座標，再用周圍像素插值。

| 方法 | 取樣範圍 | 權重 |
|---|---|---|
| 最近鄰（Nearest Neighbor） | 1 點 | 四捨五入取最近的像素 |
| 雙線性（Bilinear） | 2×2 | `w(x) = 1 − |x|`，x、y 兩方向相乘 |
| 雙三次（Bicubic） | 4×4 | Keys 三次卷積核心，a = −0.5 |

邊界處理：超出原圖的鄰點不計入，再除以實際使用的權重總和，避免邊緣變暗；旋轉後落在原圖外的區域填黑色。

## 檔案結構

```
ImageInterpolationLab/
├─ ImageInterpolationLab.slnx
├─ ImageInterpolationLab/
│  ├─ Form1.cs            ← 全部影像演算法
│  ├─ Form1.Designer.cs   ← 介面配置
│  └─ Program.cs
└─ tools/
   └─ to_gray8.py         ← 把任意圖片轉成 8 位元灰階 BMP（使用 Pillow，只用於準備測試圖）
```

## 建置

需求：Windows、Visual Studio（.NET Framework 4.7.2、x64）。

影像的讀取、儲存與顯示使用課程提供的 iImage 函式庫，**不隨本 repo 發佈**。編譯前請把以下檔案放到 `ImageInterpolationLab/`，並把 `iImage_x64.dll` 放到執行檔旁：

```
iImage_x64.cs   iType.cs   iVision_x64.cs   iVisionErr.cs   iImage_x64.dll
```

接著開啟 `ImageInterpolationLab.slnx`，平台選 x64，按 F5。

## 使用方式

1. **LoadImage** 讀入 8 位元灰階 BMP 或 TIFF（彩色圖可先用 `python tools/to_gray8.py <圖片>` 轉換）。
2. 在文字框輸入門檻、層級數、縮放倍率或旋轉角度，按對應的按鈕。
3. **SaveImage** 儲存結果。
