using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing; // Necesita System.Drawing.Common y System.Drawing.Primitives
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace DetectorMaleza_IA
{
    public class WeedResult
    {
        public Bitmap MaskImage { get; set; }
        public Bitmap OverlayImage { get; set; }
        public double InvasionPercentage { get; set; }
        public string Classification { get; set; }
        public long InferenceTimeMs { get; set; }
    }

    public class WeedDetector : IDisposable
    {
        private InferenceSession _session;
        private readonly string _modelPath;

        private const int TargetWidth = 256;
        private const int TargetHeight = 256;

        // CONSTANTES DE NORMALIZACIÓN (Estándar ImageNet)
        // El modelo aprendió con estos valores, si no los usamos, verá "ruido".
        private readonly float[] Mean = { 0.485f, 0.456f, 0.406f }; // RGB
        private readonly float[] Std = { 0.229f, 0.224f, 0.225f };  // RGB

        public WeedDetector(string modelPath)
        {
            _modelPath = modelPath;
            // Configuración de sesión (CPU por defecto)
            var options = new SessionOptions();
            _session = new InferenceSession(_modelPath, options);
        }

        public WeedResult ProcessImage(string imagePath)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();

            // Cargar imagen con OpenCV
            using var originalMat = Cv2.ImRead(imagePath);
            if (originalMat.Empty()) throw new Exception($"No se pudo cargar la imagen en: {imagePath}");

            // Redimensionar a 256x256
            using var resizedMat = new Mat();
            Cv2.Resize(originalMat, resizedMat, new OpenCvSharp.Size(TargetWidth, TargetHeight));

            // Preprocesamiento (Normalización ImageNet)
            var tensor = PreprocessToTensor(resizedMat);

            // Preparar Input
            var inputs = new List<NamedOnnxValue>
            {
                NamedOnnxValue.CreateFromTensor("input", tensor)
            };

            // Ejecutar Inferencia
            using var results = _session.Run(inputs);

            // Obtener Output
            var outputNode = results.FirstOrDefault(r => r.Name == "output") ?? results.First();
            var outputTensor = outputNode.AsTensor<float>();

            // Postprocesamiento (Generar máscaras y calcular %)
            var (maskBitmap, overlayBitmap, percentage) = PostProcess(outputTensor, resizedMat);

            watch.Stop();

            // Clasificación 
            string label = percentage > 2.0 ? "Maleza Detectada" : "Cultivo Limpio";

            return new WeedResult
            {
                MaskImage = maskBitmap,
                OverlayImage = overlayBitmap,
                InvasionPercentage = percentage,
                Classification = label,
                InferenceTimeMs = watch.ElapsedMilliseconds
            };
        }

        private DenseTensor<float> PreprocessToTensor(Mat mat)
        {
            var tensor = new DenseTensor<float>(new[] { 1, 3, TargetHeight, TargetWidth });

            for (int y = 0; y < TargetHeight; y++)
            {
                for (int x = 0; x < TargetWidth; x++)
                {
                    // OpenCV carga en BGR (Blue, Green, Red)
                    var pixel = mat.At<Vec3b>(y, x);
                    byte b = pixel.Item0;
                    byte g = pixel.Item1;
                    byte r = pixel.Item2;

                    // NORMALIZACIÓN IMAGENET: (Pixel/255 - Mean) / Std
                    // Es vital respetar el orden RGB
                    tensor[0, 0, y, x] = ((r / 255.0f) - Mean[0]) / Std[0]; // R
                    tensor[0, 1, y, x] = ((g / 255.0f) - Mean[1]) / Std[1]; // G
                    tensor[0, 2, y, x] = ((b / 255.0f) - Mean[2]) / Std[2]; // B
                }
            }
            return tensor;
        }

        private (Bitmap mask, Bitmap overlay, double percentage) PostProcess(Tensor<float> output, Mat originalResized)
        {
            using var maskMat = new Mat(TargetHeight, TargetWidth, MatType.CV_8UC1);
            int weedPixelCount = 0;
            int totalPixels = TargetWidth * TargetHeight;

            for (int y = 0; y < TargetHeight; y++)
            {
                for (int x = 0; x < TargetWidth; x++)
                {
                    // Valor crudo del modelo (Logit)
                    float rawValue = output[0, 0, y, x];

                    // Aplicar Sigmoid para convertir a probabilidad (0.0 a 1.0)
                    float probability = 1.0f / (1.0f + (float)Math.Exp(-rawValue));

                    // Umbral de confianza (0.5 es el estándar)
                    if (probability > 0.5f)
                    {
                        maskMat.Set(y, x, (byte)255); // Blanco (Maleza)
                        weedPixelCount++;
                    }
                    else
                    {
                        maskMat.Set(y, x, (byte)0);   // Negro (Fondo)
                    }
                }
            }

            // Limpieza morfológica para quitar ruido
            var kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(3, 3));
            Cv2.MorphologyEx(maskMat, maskMat, MorphTypes.Open, kernel);

            // Recalcular conteo tras limpieza
            weedPixelCount = Cv2.CountNonZero(maskMat);
            double percentage = (double)weedPixelCount / totalPixels * 100.0;

            // Crear Overlay rojo
            using var overlayMat = originalResized.Clone();
            for (int y = 0; y < TargetHeight; y++)
            {
                for (int x = 0; x < TargetWidth; x++)
                {
                    if (maskMat.At<byte>(y, x) == 255)
                    {
                        var p = overlayMat.At<Vec3b>(y, x);
                        // Pintar de rojo semitransparente
                        // Mantenemos un poco del original (0.4) y saturamos el rojo
                        overlayMat.Set(y, x, new Vec3b(
                            (byte)(p.Item0 * 0.4), 
                            (byte)(p.Item1 * 0.4),
                            255                   
                        ));
                    }
                }
            }

            return (maskMat.ToBitmap(), overlayMat.ToBitmap(), percentage);
        }

        public void Dispose()
        {
            _session?.Dispose();
        }
    }
}